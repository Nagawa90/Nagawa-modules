using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpensesModule.Models;
using ExpensesModule.Data;

namespace ExpensesModule.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ExpensesDbContext _context;

    public AdminController(UserManager<AppUser> userManager, ExpensesDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userManager.Users.ToListAsync();
        var result = new List<object>();
        
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var totalExpenses = await _context.Expenses
                .Where(e => e.UserId == user.Id)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;

            result.Add(new
            {
                id = user.Id,
                email = user.Email,
                role = roles.FirstOrDefault() ?? "User",
                isBanned = user.LockoutEnd > DateTimeOffset.UtcNow,
                totalExpenses = totalExpenses
            });
        }
        return Ok(result);
    }

    [HttpPost("ban/{id}")]
    public async Task<IActionResult> BanUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        return Ok(new { message = "Пользователь забанен" });
    }

    [HttpPost("unban/{id}")]
    public async Task<IActionResult> UnbanUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await _userManager.SetLockoutEndDateAsync(user, null);
        return Ok(new { message = "Пользователь разбанен" });
    }
}