namespace JournalApp.Services;

public interface IAuthService
{
    int CurrentUserId { get; }
    Task<bool> IsPinSetupAsync();
    Task SetupPinAsync(string pin);
    Task<bool> ValidatePinAsync(string pin);
}
