using Auth.Domain.DTOs;
using Auth.Domain.Results;

namespace Auth.Applicaton.Services;
public interface ITwoFactorService
{
    Task<Result<TwoFactorSetupDto>> SetupAuthenticatorAsync(Guid userId);
    Task<Result> EnableAuthenticatorAsync(Guid userId, string verificationCode);
    Task<Result> DisableAuthenticatorAsync(Guid userId, string password);
    Task<Result<bool>> VerifyTwoFactorCodeAsync(Guid userId, string code);
    Task<Result<TwoFactorStatusDto>> GetTwoFactorStatusAsync(Guid userId);
    Task<Result<List<string>>> GenerateBackupCodesAsync(Guid userId);
}
