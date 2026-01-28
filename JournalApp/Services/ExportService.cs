using JournalApp.Data;
using JournalApp.Models;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Linq;
using System.Text.RegularExpressions;
using QuestColors = QuestPDF.Helpers.Colors;

namespace JournalApp.Services;

public class ExportService : IExportService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IAuthService _authService;

    public ExportService(IServiceScopeFactory scopeFactory, IAuthService authService)
    {
        _scopeFactory = scopeFactory;
        _authService = authService;
    }

    public async Task<byte[]> GeneratePdfAsync(DateTime startDate, DateTime endDate)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
        var userId = _authService.CurrentUserId;

        var filter = new EntryFilterOptions
        {
            StartDate = startDate,
            EndDate = endDate
        };

        var entries = await repo.SearchAndFilterAsync(userId, filter);
        entries = entries.OrderBy(e => e.Date).ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);
                page.PageColor(QuestColors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Verdana));

                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text($"Journal Entries - {startDate:MMMM dd, yyyy} to {endDate:MMMM dd, yyyy}")
                           .FontSize(18).Bold().FontColor(QuestColors.Blue.Medium);
                        col.Item().LineHorizontal(1).LineColor(QuestColors.Grey.Lighten2);
                    });
                });

                page.Content().PaddingVertical(10).Column(col =>
                {
                    if (!entries.Any())
                    {
                        col.Item().Text("No entries found for this period.").Italic().FontColor(QuestColors.Grey.Medium);
                        return;
                    }

                    foreach (var entry in entries)
                    {
                        col.Item().BorderBottom(1).BorderColor(QuestColors.Grey.Lighten3).PaddingVertical(10).Column(entryCol =>
                        {
                            // Date
                            entryCol.Item().Text(entry.Date.ToString("dddd, MMMM dd, yyyy")).FontSize(14).Bold().FontColor(QuestColors.Blue.Darken2);
                            
                            // Title
                            entryCol.Item().Text(entry.Title).FontSize(12).Bold();

                            // Moods
                            var primaryMood = entry.Moods.FirstOrDefault(m => m.IsPrimary);
                            var secondaryMoods = entry.Moods.Where(m => !m.IsPrimary).Select(m => $"{m.Mood.Emoji} {m.Mood.Name}");
                            var moodsText = $"{primaryMood?.Mood?.Emoji} {primaryMood?.Mood?.Name}";
                            if (secondaryMoods.Any()) moodsText += " | " + string.Join(", ", secondaryMoods);
                            
                            entryCol.Item().Text(moodsText).FontSize(10).FontColor(QuestColors.DeepPurple.Medium);

                            // Tags
                            var tags = string.Join(", ", entry.Tags.Select(t => t.Tag.Name));
                            if (!string.IsNullOrEmpty(tags))
                            {
                                entryCol.Item().Text($"Tags: {tags}").FontSize(9).Italic().FontColor(QuestColors.Grey.Medium);
                            }

                            // Content (Basic Markdown Rendering)
                            entryCol.Item().PaddingTop(5).Column(contentCol => {
                                RenderMarkdown(contentCol, entry.Content);
                            });
                        });
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    private void RenderMarkdown(ColumnDescriptor column, string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown)) return;

        var lines = markdown.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        foreach (var line in lines)
        {
            if (line.StartsWith("# "))
            {
                column.Item().PaddingTop(5).Text(line.Substring(2).Trim()).FontSize(14).Bold();
            }
            else if (line.StartsWith("## "))
            {
                column.Item().PaddingTop(3).Text(line.Substring(3).Trim()).FontSize(13).Bold();
            }
            else if (line.StartsWith("### "))
            {
                column.Item().PaddingTop(2).Text(line.Substring(4).Trim()).FontSize(12).Bold();
            }
            else if (line.StartsWith("- ") || line.StartsWith("* "))
            {
                column.Item().PaddingLeft(10).Row(row =>
                {
                    row.ConstantItem(10).Text("•");
                    row.RelativeItem().Text(ApplyInlineMarkdown(line.Substring(2).Trim()));
                });
            }
            else if (Regex.IsMatch(line, @"^\d+\. "))
            {
                var match = Regex.Match(line, @"^(\d+\. )");
                column.Item().PaddingLeft(10).Row(row =>
                {
                    row.ConstantItem(20).Text(match.Groups[1].Value);
                    row.RelativeItem().Text(ApplyInlineMarkdown(line.Substring(match.Length).Trim()));
                });
            }
            else if (string.IsNullOrWhiteSpace(line))
            {
                column.Item().PaddingVertical(2);
            }
            else
            {
                column.Item().Text(ApplyInlineMarkdown(line));
            }
        }
    }

    private string ApplyInlineMarkdown(string text)
    {
        return text;
    }
}
