using Auth.Domain.DTOs;
using Auth.Domain.Results;

namespace Auth.Applicaton.Services;
public interface ILoginHistoryService
{
    Task LogLoginAttemptAsync(Guid userId, string ipAddress, string userAgent, bool isSuccessful, string? failureReason = null, Guid? sessionId = null);
    Task<Result<List<LoginHistoryDto>>> GetUserLoginHistoryAsync(Guid userId, int page = 1, int pageSize = 50);
    Task<Result<LoginHistoryStatsDto>> GetUserLoginStatsAsync(Guid userId, int days = 30);
}
