using JournalApp.Data;
using JournalApp.Models;

namespace JournalApp.Services;

public interface IJournalService
{
    Task<JournalEntry?> GetEntryForDateAsync(DateTime date);
    Task<JournalEntry> CreateOrUpdateEntryAsync(EntryViewModel model);
    Task DeleteEntryAsync(int entryId);
    Task<List<JournalEntry>> GetPagedEntriesAsync(int page, int pageSize);
    Task<List<JournalEntry>> SearchEntriesAsync(EntryFilterOptions filter);
    Task<List<JournalEntry>> GetEntryDatesInRangeAsync(DateTime start, DateTime end);
    Task<StreakInfo> GetStreakInfoAsync();
}
