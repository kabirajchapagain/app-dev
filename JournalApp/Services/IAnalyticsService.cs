using JournalApp.Models;

namespace JournalApp.Services;

public interface IAnalyticsService
{
    Task<AnalyticsViewModel> GetAnalyticsAsync(DateTime? startDate, DateTime? endDate);
}
