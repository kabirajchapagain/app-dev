using System;
using System.Threading.Tasks;

namespace JournalApp.Services;

public interface IThemeService
{
    event Action? OnThemeChanged;
    Task<string> GetThemeAsync();
    Task SetThemeAsync(string theme);
}
