using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExpensesModule.Data;
using ExpensesModule.Models;

namespace ExpensesModule.Services;

public class AuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _config;

    public AuthService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration config)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _config = config;
    }

    public async Task SeedAdminAsync()
    {
        if (!await _roleManager.RoleExistsAsync("Admin"))
            await _roleManager.CreateAsync(new IdentityRole("Admin"));
        if (!await _roleManager.RoleExistsAsync("User"))
            await _roleManager.CreateAsync(new IdentityRole("User"));

        var adminEmail = "skim0654@gmail.com";
        var existingAdmin = await _userManager.FindByEmailAsync(adminEmail);
        
        if (existingAdmin == null)
        {
            var admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Администратор",
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(admin, "32234458");
            if (result.Succeeded)
            {
                var allRoles = await _userManager.GetRolesAsync(admin);
                if (allRoles.Any()) await _userManager.RemoveFromRolesAsync(admin, allRoles);
                await _userManager.AddToRoleAsync(admin, "Admin");
                Console.WriteLine($"[SEED] Создан админ {adminEmail} с ролью Admin");
            }
        }
        else
        {
            var currentRoles = await _userManager.GetRolesAsync(existingAdmin);
            Console.WriteLine($"[SEED] Админ {adminEmail} уже есть. Текущие роли: {string.Join(",", currentRoles)}");
            
            if (currentRoles.Any())
            {
                await _userManager.RemoveFromRolesAsync(existingAdmin, currentRoles);
                Console.WriteLine($"[SEED] Удалены старые роли: {string.Join(",", currentRoles)}");
            }
            
            await _userManager.AddToRoleAsync(existingAdmin, "Admin");
            Console.WriteLine($"[SEED] Добавлена роль Admin");
        }
    }

    public async Task<(bool success, string? error)> RegisterAsync(string email, string password, string? fullName)
    {
        if (await _userManager.FindByEmailAsync(email) != null)
            return (false, "Email уже зарегистрирован");

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "User");
        return (true, null);
    }

    public async Task<(AuthResponse? response, string? error)> LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return (null, "Неверный email или пароль");

        if (!await _userManager.CheckPasswordAsync(user, password))
            return (null, "Неверный email или пароль");

        if (user.IsBanned)
            return (null, "Аккаунт заблокирован");

        var roles = await _userManager.GetRolesAsync(user);
        Console.WriteLine($"[LOGIN] {email} — роли: {string.Join(",", roles)}");
        
        var token = GenerateToken(user, roles);

        return (new AuthResponse
        {
            Token = token,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? "User",
            IsBanned = user.IsBanned
        }, null);
    }

    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var result = new List<UserDto>();

        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            result.Add(new UserDto
            {
                Id = u.Id,
                Email = u.Email ?? "",
                FullName = u.FullName,
                Role = roles.FirstOrDefault() ?? "User",
                CreatedAt = u.CreatedAt,
                IsBanned = u.IsBanned
            });
        }

        return result;
    }

    public async Task<bool> ToggleBanAsync(string userId, bool ban)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        if (user.Email == "skim0654@gmail.com") return false;
        user.IsBanned = ban;
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    public async Task<bool> MakeAdminAsync(string userId, bool makeAdmin)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        if (user.Email == "skim0654@gmail.com") return false;
        
        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Any())
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
        
        await _userManager.AddToRoleAsync(user, makeAdmin ? "Admin" : "User");
        return true;
    }

    public string? GetEmailFromToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        }
        catch
        {
            return null;
        }
    }

    private string GenerateToken(AppUser user, IList<string> roles)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _config["Jwt:Key"] ?? "NagawaSecretKey2026VeryLongAndSecure1234567890"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var primaryRole = roles.Contains("Admin") ? "Admin" : (roles.FirstOrDefault() ?? "User");
        Console.WriteLine($"[TOKEN] Генерация токена для {user.Email}. Роль в токене: {primaryRole}");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Name, user.FullName ?? user.Email!),
            new Claim(ClaimTypes.Role, primaryRole)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "Nagawa",
            audience: _config["Jwt:Audience"] ?? "Nagawa",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}