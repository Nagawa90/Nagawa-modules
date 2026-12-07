namespace ReportsModule.Models;

public class ExpenseDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public CategoryDto? Category { get; set; }
    public string? PayMethod { get; set; }
    public string? Status { get; set; }
    public string? Mcc { get; set; }
    public string? SenderPhone { get; set; }
    public string? SenderBank { get; set; }
    public string? OperationCode { get; set; }
    public string? Time { get; set; }
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ReportViewModel
{
    public List<ExpenseDto> Expenses { get; set; } = new();
    public Dictionary<string, decimal> CategoryTotals { get; set; } = new();
    public decimal GrandTotal { get; set; }
}