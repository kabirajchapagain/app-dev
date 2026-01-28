namespace JournalApp.Data;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync();
    Task<Tag?> GetByNameAsync(string name);
    Task<Tag> CreateAsync(Tag tag);
    Task<List<Tag>> SearchAsync(string query);
    Task<Tag?> GetByIdAsync(int id);
}
