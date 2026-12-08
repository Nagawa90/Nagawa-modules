namespace ReportsModule.Models;

public class ReportViewModel
{
    public List<ExpenseDto> Expenses { get; set; } = new();
    public Dictionary<string, decimal> CategoryTotals { get; set; } = new();
    public decimal GrandTotal { get; set; }
}