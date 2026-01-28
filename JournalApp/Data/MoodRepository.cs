using Microsoft.EntityFrameworkCore;

namespace JournalApp.Data;

public class MoodRepository : IMoodRepository
{
    private readonly AppDbContext _context;

    public MoodRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Mood>> GetAllAsync()
    {
        return await _context.Moods.ToListAsync();
    }

    public async Task<Mood?> GetByIdAsync(int id)
    {
        return await _context.Moods.FindAsync(id);
    }
}
