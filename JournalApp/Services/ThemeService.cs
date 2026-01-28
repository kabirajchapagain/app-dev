using JournalApp.Data;
using Microsoft.Extensions.DependencyInjection;

namespace JournalApp.Services;

public class ThemeService : IThemeService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IAuthService _authService;

    public event Action? OnThemeChanged;

    public ThemeService(IServiceScopeFactory scopeFactory, IAuthService authService)
    {
        _scopeFactory = scopeFactory;
        _authService = authService;
    }

    public async Task<string> GetThemeAsync()
    {
        int userId = _authService.CurrentUserId;
        if (userId == 0) return "Light";

        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var user = await repo.GetByIdAsync(userId);
        return user?.Theme ?? "Light";
    }

    public async Task SetThemeAsync(string theme)
    {
        int userId = _authService.CurrentUserId;
        if (userId == 0) return;

        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var user = await repo.GetByIdAsync(userId);
        if (user != null)
        {
            user.Theme = theme;
            await repo.UpdateAsync(user);
            OnThemeChanged?.Invoke();
        }
    }
}
