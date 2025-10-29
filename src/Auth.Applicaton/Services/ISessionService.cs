using Auth.Domain.DTOs;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;

namespace Auth.Applicaton.Services;
public interface ISessionService
{
    Task<Result<SessionDto>> CreateSessionAsync(AppUser user, string ipAddress, string userAgent);
    Task<Result> RevokeSessionAsync(Guid sessionId, string reason, string? revokedBy = null);
    Task<Result> RevokeAllUserSessionsAsync(Guid userId, string reason, string? revokedBy = null);
    Task<Result<List<SessionDto>>> GetUserActiveSessionsAsync(Guid userId);
    Task<Result> ValidateSessionAsync(string sessionToken);
    Task<Result> UpdateSessionActivityAsync(string sessionToken);
    Task CleanupExpiredSessionsAsync();
}
