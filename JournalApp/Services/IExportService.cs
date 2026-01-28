namespace JournalApp.Services;

public interface IExportService
{
    Task<byte[]> GeneratePdfAsync(DateTime startDate, DateTime endDate);
}
