using Microsoft.AspNetCore.Mvc;
using ExpensesModule.Models;
using ExpensesModule.Services;

namespace ExpensesModule.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        var (success, error) = await _auth.RegisterAsync(req.Email, req.Password, req.FullName);
        if (!success) return BadRequest(new { error });
        return Ok(new { message = "Регистрация успешна" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var (response, error) = await _auth.LoginAsync(req.Email, req.Password);
        if (response == null) return Unauthorized(new { error });
        return Ok(response);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return Unauthorized(new { error = "Нет токена" });

        var token = authHeader.Substring("Bearer ".Length).Trim();
        var email = _auth.GetEmailFromToken(token);
        
        if (email != "skim0654@gmail.com")
            return StatusCode(403, new { error = "Только админ" });

        var users = await _auth.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpPost("ban/{userId}")]
    public async Task<IActionResult> BanUser(string userId, [FromBody] BanRequest req)
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return Unauthorized(new { error = "Нет токена" });

        var token = authHeader.Substring("Bearer ".Length).Trim();
        var email = _auth.GetEmailFromToken(token);
        if (email != "skim0654@gmail.com")
            return StatusCode(403, new { error = "Только админ" });

        var success = await _auth.ToggleBanAsync(userId, req.Ban);
        if (!success) return BadRequest(new { error = "Не удалось изменить статус" });
        return Ok(new { message = req.Ban ? "Пользователь забанен" : "Пользователь разбанен" });
    }

    [HttpPost("role/{userId}")]
    public async Task<IActionResult> ChangeRole(string userId, [FromBody] RoleRequest req)
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return Unauthorized(new { error = "Нет токена" });

        var token = authHeader.Substring("Bearer ".Length).Trim();
        var email = _auth.GetEmailFromToken(token);
        if (email != "skim0654@gmail.com")
            return StatusCode(403, new { error = "Только админ" });

        var success = await _auth.MakeAdminAsync(userId, req.MakeAdmin);
        if (!success) return BadRequest(new { error = "Не удалось изменить роль" });
        return Ok(new { message = req.MakeAdmin ? "Роль изменена на Admin" : "Роль изменена на User" });
    }
}

public class BanRequest { public bool Ban { get; set; } }
public class RoleRequest { public bool MakeAdmin { get; set; } }