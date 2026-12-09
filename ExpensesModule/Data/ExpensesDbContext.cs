using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ExpensesModule.Models;

namespace ExpensesModule.Data;

public class ExpensesDbContext : IdentityDbContext<AppUser>
{
    public ExpensesDbContext(DbContextOptions<ExpensesDbContext> options) : base(options) { }

    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Еда" },
            new Category { Id = 2, Name = "Транспорт" },
            new Category { Id = 3, Name = "Развлечения" },
            new Category { Id = 4, Name = "Здоровье" }
        );

        modelBuilder.Entity<Expense>().HasData(
            new Expense { Id = 1, Amount = 178.56m, Date = new DateTime(2026, 12, 6, 16, 50, 0), Description = "Бристоль", CategoryId = 1, PayMethod = "Карта Nagawa", Status = "Выполнено" },
            new Expense { Id = 2, Amount = 118m, Date = new DateTime(2026, 12, 5, 19, 45, 0), Description = "Такси", CategoryId = 2, PayMethod = "Карта Nagawa", Status = "Выполнено" },
            new Expense { Id = 3, Amount = 202.08m, Date = new DateTime(2026, 12, 5, 15, 5, 0), Description = "Пятёрочка", CategoryId = 1, PayMethod = "Карта Nagawa", Status = "Выполнено" }
        );
    }
}