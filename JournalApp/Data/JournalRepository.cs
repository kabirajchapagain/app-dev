using Microsoft.EntityFrameworkCore;
using JournalApp.Models;

namespace JournalApp.Data;

public class JournalRepository : IJournalRepository
{
    private readonly AppDbContext _context;

    public JournalRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JournalEntry?> GetByDateAsync(int userId, DateTime date)
    {
        return await _context.JournalEntries
            .Include(e => e.Moods)
            .Include(e => e.Tags)
            .FirstOrDefaultAsync(e => e.UserId == userId && e.Date.Date == date.Date);
    }

    public async Task<List<JournalEntry>> GetAllByUserAsync(int userId)
    {
        return await _context.JournalEntries
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<JournalEntry> AddAsync(JournalEntry entry)
    {
        _context.JournalEntries.Add(entry);
        await _context.SaveChangesAsync();
        return entry;
    }

    public async Task UpdateAsync(JournalEntry entry)
    {
        entry.UpdatedAt = DateTime.UtcNow;
        _context.JournalEntries.Update(entry);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entry = await _context.JournalEntries.FindAsync(id);
        if (entry != null)
        {
            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<JournalEntry>> GetPagedAsync(int userId, int page, int pageSize)
    {
        return await _context.JournalEntries
            .Include(e => e.Moods).ThenInclude(m => m.Mood)
            .Include(e => e.Tags).ThenInclude(t => t.Tag)
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.Date)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<JournalEntry>> SearchAndFilterAsync(int userId, EntryFilterOptions filter)
    {
        var query = _context.JournalEntries
            .Include(e => e.Moods).ThenInclude(m => m.Mood)
            .Include(e => e.Tags).ThenInclude(t => t.Tag)
            .Where(e => e.UserId == userId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.ToLower();
            query = query.Where(e => e.Title.ToLower().Contains(search) || e.Content.ToLower().Contains(search));
        }

        if (filter.StartDate.HasValue)
        {
            query = query.Where(e => e.Date.Date >= filter.StartDate.Value.Date);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(e => e.Date.Date <= filter.EndDate.Value.Date);
        }

        if (filter.MoodIds != null && filter.MoodIds.Any())
        {
            query = query.Where(e => e.Moods.Any(m => filter.MoodIds.Contains(m.MoodId)));
        }

        if (filter.TagIds != null && filter.TagIds.Any())
        {
            query = query.Where(e => e.Tags.Any(t => filter.TagIds.Contains(t.TagId)));
        }

        return await query.OrderByDescending(e => e.Date).ToListAsync();
    }

    public async Task<JournalEntry?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.JournalEntries
            .Include(e => e.Moods)
            .Include(e => e.Tags)
            .FirstOrDefaultAsync(e => e.Id == id);
    }
}
