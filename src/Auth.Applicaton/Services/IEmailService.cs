using Auth.Domain.Results;

namespace Auth.Applicaton.Services;
public interface IEmailService
{
    Task<Result> SendPasswordResetEmailAsync(string email, string resetLink);
    Task<Result> SendPasswordChangedConfirmationAsync(string email);
    Task<Result> SendTwoFactorCodeAsync(string email, string code);
    Task<Result> SendSecurityAlertAsync(string email, string alertMessage);
    Task<Result> SendWelcomeEmailAsync(string email, string firstName);
    Task<Result> SendAccountLockedEmailAsync(string email, DateTime lockoutEnd);
    Task<Result> SendSessionRevokedEmailAsync(string email, string reason, string deviceInfo);
}
