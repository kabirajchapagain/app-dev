using JournalApp.Data;
using JournalApp.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

namespace JournalApp.Services;

public class JournalService : IJournalService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IAuthService _authService;

    public JournalService(IServiceScopeFactory scopeFactory, IAuthService authService)
    {
        _scopeFactory = scopeFactory;
        _authService = authService;
    }

    public async Task<JournalEntry?> GetEntryForDateAsync(DateTime date)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
        return await repo.GetByDateAsync(_authService.CurrentUserId, date);
    }

    public async Task<JournalEntry> CreateOrUpdateEntryAsync(EntryViewModel model)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        int userId = _authService.CurrentUserId;
        DateTime date = model.Date ?? DateTime.Today;

        var entry = await repo.GetByDateAsync(userId, date);
        
        if (entry == null)
        {
            entry = new JournalEntry
            {
                UserId = userId,
                Date = date.Date,
                CreatedAt = DateTime.UtcNow
            };
            entry = await repo.AddAsync(entry);
        }

        entry.Title = model.Title;
        entry.Content = model.Content;
        entry.WordCount = CountWords(model.Content);
        entry.UpdatedAt = DateTime.UtcNow;

        // Clear existing moods and tags for this entry
        var existingMoods = db.EntryMoods.Where(em => em.EntryId == entry.Id);
        db.EntryMoods.RemoveRange(existingMoods);

        var existingTags = db.EntryTags.Where(et => et.EntryId == entry.Id);
        db.EntryTags.RemoveRange(existingTags);
        await db.SaveChangesAsync();

        // Add Moods
        if (model.PrimaryMoodId.HasValue)
        {
            db.EntryMoods.Add(new EntryMood { EntryId = entry.Id, MoodId = model.PrimaryMoodId.Value, IsPrimary = true });
        }

        foreach (var moodId in model.SecondaryMoodIds.Take(2))
        {
            if (moodId != model.PrimaryMoodId)
            {
                db.EntryMoods.Add(new EntryMood { EntryId = entry.Id, MoodId = moodId, IsPrimary = false });
            }
        }

        // Add Tags
        foreach (var tagId in model.TagIds)
        {
            db.EntryTags.Add(new EntryTag { EntryId = entry.Id, TagId = tagId });
        }

        await db.SaveChangesAsync();
        await repo.UpdateAsync(entry);

        return entry;
    }

    public async Task DeleteEntryAsync(int entryId)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
        await repo.DeleteAsync(entryId);
    }

    public async Task<List<JournalEntry>> GetPagedEntriesAsync(int page, int pageSize)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
        return await repo.GetPagedAsync(_authService.CurrentUserId, page, pageSize);
    }

    public async Task<List<JournalEntry>> SearchEntriesAsync(EntryFilterOptions filter)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
        return await repo.SearchAndFilterAsync(_authService.CurrentUserId, filter);
    }

    public async Task<List<JournalEntry>> GetEntryDatesInRangeAsync(DateTime start, DateTime end)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
        var filter = new EntryFilterOptions { StartDate = start, EndDate = end };
        return await repo.SearchAndFilterAsync(_authService.CurrentUserId, filter);
    }

    public async Task<StreakInfo> GetStreakInfoAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
        var entries = await repo.GetAllByUserAsync(_authService.CurrentUserId);
        
        var dates = entries.Select(e => e.Date.Date).Distinct().OrderByDescending(d => d).ToList();
        var info = new StreakInfo
        {
            TotalEntries = entries.Count,
            EntriesLast30Days = dates.Count(d => d >= DateTime.Today.AddDays(-30)),
            LastEntryDate = dates.FirstOrDefault()
        };

        if (dates.Count == 0) return info;

        // Current Streak
        int current = 0;
        DateTime checkDate = DateTime.Today;
        
        // If no entry today, check if there was one yesterday to keep streak alive
        if (!dates.Contains(checkDate))
        {
            checkDate = checkDate.AddDays(-1);
        }

        while (dates.Contains(checkDate))
        {
            current++;
            checkDate = checkDate.AddDays(-1);
        }
        info.CurrentStreak = current;

        // Longest Streak
        int max = 0;
        int temp = 0;
        var ascendingDates = dates.OrderBy(d => d).ToList();
        if (ascendingDates.Count > 0)
        {
            temp = 1;
            max = 1;
            for (int i = 1; i < ascendingDates.Count; i++)
            {
                if (ascendingDates[i] == ascendingDates[i - 1].AddDays(1))
                {
                    temp++;
                }
                else
                {
                    max = Math.Max(max, temp);
                    temp = 1;
                }
            }
            max = Math.Max(max, temp);
        }
        info.LongestStreak = max;

        // Missed Days (last 30 days or from start)
        DateTime startDate = ascendingDates.First();
        if (startDate < DateTime.Today.AddDays(-30)) startDate = DateTime.Today.AddDays(-30);
        
        for (var d = startDate; d < DateTime.Today; d = d.AddDays(1))
        {
            if (!dates.Contains(d))
            {
                info.MissedDays.Add(d);
            }
        }

        return info;
    }

    private int CountWords(string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return 0;
        return Regex.Matches(content, @"\b\w+\b").Count;
    }
}
