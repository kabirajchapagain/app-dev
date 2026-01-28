using JournalApp.Data;
using JournalApp.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace JournalApp.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IAuthService _authService;

    public AnalyticsService(IServiceScopeFactory scopeFactory, IAuthService authService)
    {
        _scopeFactory = scopeFactory;
        _authService = authService;
    }

    public async Task<AnalyticsViewModel> GetAnalyticsAsync(DateTime? startDate, DateTime? endDate)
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
        var vm = new AnalyticsViewModel
        {
            TotalEntries = entries.Count,
            AverageWordCount = entries.Count > 0 ? entries.Average(e => e.WordCount) : 0
        };

        if (entries.Count == 0) return vm;

        // Mood Distribution (Group by Category: Positive, Neutral, Negative)
        var moods = entries.SelectMany(e => e.Moods)
                           .Where(em => em.IsPrimary)
                           .Select(em => em.Mood)
                           .Where(m => m != null) // Filter out null moods
                           .ToList();

        vm.MoodDistribution = moods.GroupBy(m => m!.Category)
                                   .ToDictionary(g => g.Key, g => g.Count());

        foreach (var category in vm.MoodDistribution)
        {
            vm.MoodDistributionPercent[category.Key] = Math.Round((double)category.Value / entries.Count * 100, 1);
        }

        // Most Frequent Mood
        var topMood = moods.GroupBy(m => m!.Name)
                           .OrderByDescending(g => g.Count())
                           .FirstOrDefault();
        
        if (topMood != null)
        {
            var icon = topMood.FirstOrDefault();
            vm.MostFrequentMood = topMood.Key;
            vm.MostFrequentMoodEmoji = icon?.Emoji ?? "❓";
        }

        // Top 10 Tags
        var allTags = entries.SelectMany(e => e.Tags)
                            .Select(et => et.Tag?.Name)
                            .Where(name => name != null)
                            .Cast<string>()
                            .ToList();

        vm.TopTags = allTags.GroupBy(name => name)
                            .OrderByDescending(g => g.Count())
                            .Take(10)
                            .ToDictionary(g => g.Key, g => g.Count());

        // Tag Breakdown (Percentage of entries per tag)
        vm.TagBreakdown = allTags.GroupBy(name => name)
                                 .ToDictionary(g => g.Key, g => entries.Count > 0 ? Math.Round((double)g.Count() / entries.Count * 100, 1) : 0);

        // Word Count Trends (Group by date, fill gaps with 0)
        if (startDate.HasValue && endDate.HasValue)
        {
            var start = startDate.Value.Date;
            var end = endDate.Value.Date;
            var days = (end - start).Days + 1;

            if (days > 0 && days <= 366)
            {
                var entryGroups = entries.GroupBy(e => e.Date.Date)
                                        .ToDictionary(g => g.Key, g => (int)g.Average(e => e.WordCount));

                for (int i = 0; i < days; i++)
                {
                    var currentDate = start.AddDays(i);
                    vm.WordCountTrends.Add(new WordCountTrend
                    {
                        Date = currentDate,
                        WordCount = entryGroups.ContainsKey(currentDate) ? entryGroups[currentDate] : 0
                    });
                }
            }
            else
            {
                vm.WordCountTrends = entries.OrderBy(e => e.Date)
                                            .GroupBy(e => e.Date.Date)
                                            .Select(g => new WordCountTrend { Date = g.Key, WordCount = (int)g.Average(e => e.WordCount) })
                                            .ToList();
            }
        }
        else
        {
            vm.WordCountTrends = entries.OrderBy(e => e.Date)
                                        .GroupBy(e => e.Date.Date)
                                        .Select(g => new WordCountTrend { Date = g.Key, WordCount = (int)g.Average(e => e.WordCount) })
                                        .ToList();
        }

        return vm;
    }
}
