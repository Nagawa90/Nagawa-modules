using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ReportsModule.Models;
using ReportsModule.Services;

namespace ReportsModule.Pages;

public class ReportModel : PageModel
{
    private readonly ExpensesApiClient _apiClient;

    public ReportModel(ExpensesApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [BindProperty(SupportsGet = true)]
    public string? SelectedCategory { get; set; }

    [BindProperty]
    public DateTime? StartDate { get; set; }

    [BindProperty]
    public DateTime? EndDate { get; set; }

    public ReportViewModel? Report { get; set; }

    public async Task OnGetAsync()
    {
        await LoadReportAsync();
        if (!string.IsNullOrEmpty(SelectedCategory) && Report != null)
        {
            var filtered = Report.Expenses.Where(e => e.Category?.Name == SelectedCategory).ToList();
            Report = new ReportViewModel
            {
                Expenses = filtered,
                CategoryTotals = filtered.GroupBy(e => e.Category?.Name ?? "Прочее")
                    .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount)),
                GrandTotal = filtered.Sum(e => e.Amount)
            };
        }
    }

    public async Task OnPostAsync()
    {
        await LoadReportAsync();
        if (!string.IsNullOrEmpty(SelectedCategory) && Report != null)
        {
            var filtered = Report.Expenses.Where(e => e.Category?.Name == SelectedCategory).ToList();
            Report = new ReportViewModel
            {
                Expenses = filtered,
                CategoryTotals = filtered.GroupBy(e => e.Category?.Name ?? "Прочее")
                    .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount)),
                GrandTotal = filtered.Sum(e => e.Amount)
            };
        }
    }

    private async Task LoadReportAsync()
    {
        var expenses = await _apiClient.GetExpensesAsync(StartDate, EndDate);
        var categories = await _apiClient.GetCategoriesAsync();

        Report = new ReportViewModel
        {
            Expenses = expenses,
            CategoryTotals = expenses
                .GroupBy(e => e.Category?.Name ?? "Без категории")
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount)),
            GrandTotal = expenses.Sum(e => e.Amount)
        };
    }
}