using Microsoft.EntityFrameworkCore;
using ExpensesModule.Models;

namespace ExpensesModule.Data;

public class ExpensesDbContext : DbContext
{
    public ExpensesDbContext(DbContextOptions<ExpensesDbContext> options) : base(options) { }

    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Еда" },
            new Category { Id = 2, Name = "Транспорт" },
            new Category { Id = 3, Name = "Развлечения" },
            new Category { Id = 4, Name = "Здоровье" }
        );

        modelBuilder.Entity<Expense>().HasData(
            new Expense { Id = 1, Amount = 178.56m, Date = new DateTime(2026, 12, 6, 16, 50, 0), Description = "Бристоль", CategoryId = 1, PayMethod = "Карта Nagawa", Status = "В обработке", Mcc = "5499", Time = "Вчера, 16:50" },
            new Expense { Id = 2, Amount = 118m, Date = new DateTime(2026, 12, 5, 19, 45, 0), Description = "Такси", CategoryId = 2, PayMethod = "Карта Nagawa", Status = "Выполнено", Mcc = "3990", Time = "5 декабря, 19:45" },
            new Expense { Id = 3, Amount = 202.08m, Date = new DateTime(2026, 12, 5, 15, 5, 0), Description = "Пятёрочка", CategoryId = 1, PayMethod = "Карта Nagawa", Status = "В обработке", Mcc = "5411", Time = "5 декабря, 15:05" },
            new Expense { Id = 4, Amount = 46m, Date = new DateTime(2026, 12, 4, 6, 36, 0), Description = "Перевод от Данияр З.", CategoryId = 3, PayMethod = "Карта Nagawa", Status = "Выполнено", SenderPhone = "+7 937 627-27-69", SenderBank = "T-Банк", OperationCode = "A633S0636333690R0B10010011910503", Time = "4 декабря, 06:36" }
        );
    }
}