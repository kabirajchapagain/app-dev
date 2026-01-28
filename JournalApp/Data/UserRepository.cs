using Microsoft.EntityFrameworkCore;

namespace JournalApp.Data;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<bool> CheckPinExistsAsync()
    {
        return await _context.Users.AnyAsync(u => !string.IsNullOrEmpty(u.PinHash));
    }

    public async Task<User> CreateUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
    
    public async Task<User?> GetDefaultUserAsync()
    {
        return await _context.Users.FirstOrDefaultAsync();
    }
}
