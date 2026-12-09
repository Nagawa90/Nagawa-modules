using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpensesModule.Data;
using ExpensesModule.Models;
using ExpensesModule.Services;

namespace ExpensesModule.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly ExpensesDbContext _db;
    private readonly AuthService _auth;

    public ExpensesController(ExpensesDbContext db, AuthService auth)
    {
        _db = db;
        _auth = auth;
    }

    private string? GetCurrentEmail()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return null;
        var token = authHeader.Substring("Bearer ".Length).Trim();
        return _auth.GetEmailFromToken(token);
    }

    private bool IsAdmin(string? email) => email == "skim0654@gmail.com";

    [HttpGet]
    public async Task<ActionResult<List<Expense>>> GetExpenses(
        [FromQuery] string? category,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] string? search)
    {
        var email = GetCurrentEmail();
        var query = _db.Expenses.Include(e => e.Category).AsQueryable();

        if (!IsAdmin(email))
            query = query.Where(e => e.UserEmail == email);

        if (!string.IsNullOrEmpty(category))
            query = query.Where(e => e.Category != null && e.Category.Name == category);
        if (startDate.HasValue)
            query = query.Where(e => e.Date >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(e => e.Date <= endDate.Value);
        if (!string.IsNullOrEmpty(search))
            query = query.Where(e => e.Description != null && e.Description.Contains(search));

        var expenses = await query.OrderByDescending(e => e.Date).ToListAsync();
        return Ok(expenses);
    }

    [HttpGet("all")]
    public async Task<ActionResult<List<Expense>>> GetAllExpenses()
    {
        var email = GetCurrentEmail();
        if (!IsAdmin(email))
            return Forbid();

        var expenses = await _db.Expenses
            .Include(e => e.Category)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
        return Ok(expenses);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<Category>>> GetCategories()
    {
        return Ok(await _db.Categories.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Expense>> GetExpense(int id)
    {
        var expense = await _db.Expenses
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (expense == null) return NotFound(new { error = "Не найдено" });
        return Ok(expense);
    }

    [HttpPost]
    public async Task<ActionResult<Expense>> CreateExpense(Expense expense)
    {
        if (string.IsNullOrEmpty(expense.Description))
            return BadRequest(new { error = "Описание обязательно" });
        if (expense.Amount == 0)
            return BadRequest(new { error = "Сумма не может быть 0" });
        if (expense.Amount > 0) expense.Amount = -expense.Amount;

        expense.UserEmail = GetCurrentEmail();

        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        var created = await _db.Expenses
            .Include(e => e.Category)
            .FirstAsync(e => e.Id == expense.Id);
        return CreatedAtAction(nameof(GetExpense), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExpense(int id, Expense expense)
    {
        if (id != expense.Id) return BadRequest(new { error = "ID не совпадает" });
        var existing = await _db.Expenses.FindAsync(id);
        if (existing == null) return NotFound(new { error = "Не найдено" });

        existing.Amount = expense.Amount > 0 ? -expense.Amount : expense.Amount;
        existing.Description = expense.Description;
        existing.CategoryId = expense.CategoryId;
        existing.Date = expense.Date;
        existing.PayMethod = expense.PayMethod;
        existing.Status = expense.Status;

        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExpense(int id)
    {
        var expense = await _db.Expenses.FindAsync(id);
        if (expense == null) return NotFound(new { error = "Не найдено" });
        _db.Expenses.Remove(expense);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Удалено" });
    }

    [HttpGet("stats")]
    public async Task<ActionResult<object>> GetStats(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var email = GetCurrentEmail();
        var query = _db.Expenses.Include(e => e.Category).AsQueryable();

        if (!IsAdmin(email))
            query = query.Where(e => e.UserEmail == email);
        if (startDate.HasValue) query = query.Where(e => e.Date >= startDate.Value);
        if (endDate.HasValue) query = query.Where(e => e.Date <= endDate.Value);

        var expenses = await query.ToListAsync();

        var byCategory = expenses
            .GroupBy(e => e.Category?.Name ?? "Прочее")
            .Select(g => new { category = g.Key, total = Math.Abs(g.Sum(e => e.Amount)), count = g.Count() })
            .OrderByDescending(x => x.total)
            .ToList();

        var totalSpent = Math.Abs(expenses.Sum(e => e.Amount));
        var byDate = expenses
            .GroupBy(e => e.Date.Date)
            .Select(g => new { date = g.Key.ToString("yyyy-MM-dd"), total = Math.Abs(g.Sum(e => e.Amount)) })
            .OrderBy(x => x.date)
            .ToList();

        return Ok(new
        {
            totalSpent,
            totalOperations = expenses.Count,
            averageCheck = expenses.Count > 0 ? totalSpent / expenses.Count : 0,
            byCategory,
            byDate
        });
    }
}