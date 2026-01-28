namespace JournalApp.Data;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<bool> CheckPinExistsAsync();
    Task<User> CreateUserAsync(User user);
    Task UpdateAsync(User user);
    Task<User?> GetDefaultUserAsync();
}
