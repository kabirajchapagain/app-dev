using JournalApp.Data;
using BCrypt.Net;
using Microsoft.Extensions.DependencyInjection;

namespace JournalApp.Services;

public class AuthService : IAuthService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private int _currentUserId;

    public int CurrentUserId => _currentUserId;

    public AuthService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<bool> IsPinSetupAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        return await repo.CheckPinExistsAsync();
    }

    public async Task SetupPinAsync(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin)) return;
        string trimmedPin = pin.Trim();

        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        // BCrypt work factor 12
        string hash = BCrypt.Net.BCrypt.HashPassword(trimmedPin, 12);
        
        var user = await repo.GetDefaultUserAsync();
        if (user == null)
        {
            user = new User
            {
                PinHash = hash,
                CreatedAt = DateTime.UtcNow
            };
            await repo.CreateUserAsync(user);
        }
        else
        {
            user.PinHash = hash;
            await repo.UpdateAsync(user);
        }
        _currentUserId = user.Id;
    }

    public async Task<bool> ValidatePinAsync(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin)) return false;
        string trimmedPin = pin.Trim();

        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        
        var user = await repo.GetDefaultUserAsync();
        if (user == null || string.IsNullOrEmpty(user.PinHash)) 
        {
            return false;
        }

        try 
        {
            bool isValid = BCrypt.Net.BCrypt.Verify(trimmedPin, user.PinHash);
            if (isValid)
            {
                _currentUserId = user.Id;
            }
            return isValid;
        }
        catch (Exception ex)
        {
            // Logging would go here
            return false;
        }
    }
}
