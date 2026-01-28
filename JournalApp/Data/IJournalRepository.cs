using JournalApp.Models;

namespace JournalApp.Data;

public interface IJournalRepository
{
    Task<JournalEntry?> GetByDateAsync(int userId, DateTime date);
    Task<List<JournalEntry>> GetAllByUserAsync(int userId);
    Task<JournalEntry> AddAsync(JournalEntry entry);
    Task UpdateAsync(JournalEntry entry);
    Task DeleteAsync(int id);
    Task<List<JournalEntry>> GetPagedAsync(int userId, int page, int pageSize);
    Task<List<JournalEntry>> SearchAndFilterAsync(int userId, EntryFilterOptions filter);
    Task<JournalEntry?> GetByIdWithDetailsAsync(int id);
}
