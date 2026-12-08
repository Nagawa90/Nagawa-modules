using System;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ReportsModule.Models;
using System.Globalization;

namespace ReportsModule.Services;

public class PdfReportService
{
    public byte[] Generate(ReportViewModel report, DateTime? startDate, DateTime? endDate, string? category)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.UseSystemFonts = true;

        var ru = new CultureInfo("ru-RU");
        var totalOps = report.Expenses.Count;
        var grandTotal = report.GrandTotal;
        var avgCheck = totalOps > 0 ? grandTotal / totalOps : 0;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text("Nagawa")
                            .FontFamily("Arial").FontSize(24).Bold();
                        row.RelativeItem().AlignRight().Text($"Отчёт: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Medium);
                    });
                    col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    col.Item().PaddingTop(12).Text("Личные расходы")
                        .FontSize(18).Bold();

                    var periodText = "Период: ";
                    if (startDate.HasValue && endDate.HasValue)
                        periodText += $"{startDate.Value:dd.MM.yyyy} — {endDate.Value:dd.MM.yyyy}";
                    else if (startDate.HasValue)
                        periodText += $"с {startDate.Value:dd.MM.yyyy}";
                    else if (endDate.HasValue)
                        periodText += $"по {endDate.Value:dd.MM.yyyy}";
                    else
                        periodText += "весь";

                    if (!string.IsNullOrEmpty(category))
                        periodText += $" · Категория: {category}";

                    col.Item().PaddingTop(4).Text(periodText)
                        .FontSize(10).FontColor(Colors.Grey.Medium);
                });

                page.Content().PaddingVertical(20).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Element(el => KpiCard(el, "Всего расходов", $"{grandTotal:N2} ₽", $"{totalOps} операций"));
                        row.RelativeItem().Element(el => KpiCard(el, "Средний чек", $"{avgCheck:N2} ₽", "на операцию"));
                    });

                    col.Item().PaddingTop(20).Text("Транзакции").FontSize(14).Bold();

                    var grouped = report.Expenses.GroupBy(e => e.Date.Date).OrderByDescending(g => g.Key);
                    foreach (var group in grouped)
                    {
                        var dayTotal = group.Sum(e => e.Amount);
                        col.Item().Column(dayCol =>
                        {
                            dayCol.Item().Row(row =>
                            {
                                row.RelativeItem().Text(group.Key.ToString("d MMMM yyyy", ru))
                                    .FontSize(11).Bold();
                                row.RelativeItem().AlignRight().Text($"-{dayTotal:N2} ₽")
                                    .FontSize(11).Bold().FontColor(Colors.Red.Medium);
                            });
                            dayCol.Item().PaddingTop(4).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten3);

                            foreach (var e in group)
                            {
                                dayCol.Item().PaddingVertical(4).Row(row =>
                                {
                                    row.RelativeItem(3).Text(e.Description).FontSize(10);
                                    row.RelativeItem(2).Text(e.Category?.Name ?? "—")
                                        .FontSize(9).FontColor(Colors.Grey.Medium);
                                    row.RelativeItem().AlignRight().Text($"-{Math.Abs(e.Amount):N2} ₽")
                                        .FontSize(10).Bold();
                                });
                            }
                            dayCol.Item().PaddingBottom(8);
                        });
                    }

                    if (report.CategoryTotals.Any())
                    {
                        col.Item().PaddingTop(16).Text("Разбивка по категориям").FontSize(14).Bold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(2);
                                cols.RelativeColumn();
                                cols.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Категория").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Сумма").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Доля").Bold();
                            });
                            foreach (var c in report.CategoryTotals.OrderByDescending(x => x.Value))
                            {
                                var pct = grandTotal > 0 ? (c.Value / grandTotal * 100) : 0;
                                table.Cell().Element(CellStyle).Text(c.Key);
                                table.Cell().Element(CellStyle).AlignRight().Text($"{c.Value:N2} ₽");
                                table.Cell().Element(CellStyle).AlignRight().Text($"{pct:F0}%");
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Nagawa · ").FontSize(8).FontColor(Colors.Grey.Medium);
                    t.Span("Придумано и разработано великим нагавой").FontSize(8).FontColor(Colors.Grey.Medium);
                });
            });
        }).GeneratePdf();
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container.PaddingVertical(4).PaddingHorizontal(2);
    }

    private static void KpiCard(IContainer container, string label, string value, string sub)
    {
        container.Background(Colors.Grey.Lighten4)
            .Padding(12)
            .Column(col =>
            {
                col.Item().Text(label).FontSize(9).FontColor(Colors.Grey.Medium);
                col.Item().PaddingTop(4).Text(value).FontSize(18).Bold();
                col.Item().PaddingTop(2).Text(sub).FontSize(8).FontColor(Colors.Grey.Medium);
            });
    }
}