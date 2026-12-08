using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ReportsModule.Services;
using ReportsModule.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpClient("ExpensesApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5024/api/");
});
builder.Services.AddScoped<ExpensesApiClient>();
builder.Services.AddSingleton<PdfReportService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.MapGet("/Report/DownloadPdf", async (HttpContext ctx, PdfReportService pdf,
    ExpensesApiClient api,
    [FromQuery] string? StartDate, [FromQuery] string? EndDate, [FromQuery] string? SelectedCategory) =>
{
    // Получаем данные через API
    var expenses = await api.GetExpensesAsync();
    
    // Фильтруем
    if (DateTime.TryParse(StartDate, out var start))
        expenses = expenses.Where(e => e.Date >= start).ToList();
    if (DateTime.TryParse(EndDate, out var end))
        expenses = expenses.Where(e => e.Date <= end).ToList();
    if (!string.IsNullOrEmpty(SelectedCategory))
        expenses = expenses.Where(e => e.Category?.Name == SelectedCategory).ToList();
    
    var report = new ReportViewModel
    {
        Expenses = expenses,
        CategoryTotals = expenses.GroupBy(e => e.Category?.Name ?? "Прочее")
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount)),
        GrandTotal = expenses.Sum(e => e.Amount)
    };
    
    var bytes = pdf.Generate(report, 
        DateTime.TryParse(StartDate, out var s) ? s : null,
        DateTime.TryParse(EndDate, out var e) ? e : null,
        SelectedCategory);
    
    return Results.File(bytes, "application/pdf", $"otchet-{DateTime.Now:yyyyMMdd}.pdf");
});

app.Run();