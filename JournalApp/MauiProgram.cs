using Microsoft.Extensions.Logging;
using JournalApp.Data;
using JournalApp.Services;
using MudBlazor.Services;

namespace JournalApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Register MudBlazor
        builder.Services.AddMudServices();

        // Register DbContext
        builder.Services.AddDbContext<AppDbContext>();

        // Register Repositories as Scoped
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IJournalRepository, JournalRepository>();
        builder.Services.AddScoped<IMoodRepository, MoodRepository>();
        builder.Services.AddScoped<ITagRepository, TagRepository>();

        // Register Services as Singleton
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<IThemeService, ThemeService>();
        builder.Services.AddSingleton<IJournalService, JournalService>();
        builder.Services.AddSingleton<IAnalyticsService, AnalyticsService>();
        builder.Services.AddSingleton<IExportService, ExportService>();

        // QuestPDF license
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

        var app = builder.Build();

        // Initialize Database
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            try 
            {
                db.Database.EnsureCreated();
                // Check if moods are seeded, if not, something went wrong with init
                if (!db.Moods.Any())
                {
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DB Init Error: {ex.Message}");
                try
                {
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();
                }
                catch { }
            }
        }

        return app;
    }
}
