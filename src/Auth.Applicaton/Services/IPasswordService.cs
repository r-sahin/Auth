using Auth.Domain.Results;

namespace Auth.Applicaton.Services;
public interface IPasswordService
{
    Task<Result> RequestPasswordResetAsync(string email);
    Task<Result> ResetPasswordAsync(string token, string newPassword);
    Task<Result> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
    Task<Result> ValidatePasswordResetTokenAsync(string token);
}
