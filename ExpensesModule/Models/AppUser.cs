using Microsoft.AspNetCore.Identity;

namespace ExpensesModule.Models;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsEmailConfirmed { get; set; }
    public bool IsBanned { get; set; }
}