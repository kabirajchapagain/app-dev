namespace JournalApp.Data;

public interface IMoodRepository
{
    Task<List<Mood>> GetAllAsync();
    Task<Mood?> GetByIdAsync(int id);
}
