using Auth.Applicaton.Services;
using Auth.Domain.DTOs;
using Auth.Domain.Entities.UserLoginHistory;
using Auth.Domain.Results;
using Auth.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Auth.Infrastructure.Services;
public sealed class LoginHistoryService(AppDbContext context, ILogger<LoginHistoryService> logger, IUnitOfWork unitOfWork, IGeoLocationService geoLocationService, IDeviceDetectionService deviceDetectionService) : ILoginHistoryService
{
    public async Task<Result<List<LoginHistoryDto>>> GetUserLoginHistoryAsync(Guid userId, int page = 1, int pageSize = 50)
    {
        try
        {
            var query = context.UserLoginHistories
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.LoginTime);

            var totalCount = await query.CountAsync();

            var history = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(h => new LoginHistoryDto
                {
                    Id = h.Id,
                    DeviceInfo = h.DeviceInfo,
                    IpAddress = h.IpAddress,
                    Location = h.Location,
                    LoginTime = h.LoginTime,
                    IsSuccessful = h.IsSuccessful,
                    FailureReason = h.FailureReason
                })
                .ToListAsync();

            logger.LogDebug("Retrieved {Count} login history records for user {UserId} (page {Page})",
                history.Count, userId, page);

            return Result.Success(history);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get login history for user {UserId}", userId);
            return Result.Failure<List<LoginHistoryDto>>("Failed to get login history");
        }
    }

    public async Task LogLoginAttemptAsync(Guid userId, string ipAddress, string userAgent, bool isSuccessful, string? failureReason = null, Guid? sessionId = null)
    {
        try
        {
            var deviceInfo = deviceDetectionService.GetDeviceInfo(userAgent);
            var location = await geoLocationService.GetLocationFromIpAsync(ipAddress);

            var loginHistory = new UserLoginHistory
            {
                UserId = userId,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                DeviceInfo = deviceInfo,
                Location = location,
                LoginTime = DateTime.UtcNow,
                IsSuccessful = isSuccessful,
                FailureReason = failureReason,
                SessionId = sessionId
            };

            context.UserLoginHistories.Add(loginHistory);
            await unitOfWork.SaveChangesAsync();

            var logLevel = isSuccessful ? LogLevel.Information : LogLevel.Warning;
            logger.Log(logLevel, "Login attempt logged for user {UserId}: {Success} from {DeviceInfo} at {Location}. Reason: {Reason}",
                userId, isSuccessful ? "SUCCESS" : "FAILED", deviceInfo, location, failureReason ?? "N/A");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to log login attempt for user {UserId}", userId);
        }
    }

    private static string ExtractDeviceInfo(string userAgent)
    {
        if (userAgent.Contains("Windows"))
            return userAgent.Contains("Chrome") ? "Chrome on Windows" :
                   userAgent.Contains("Firefox") ? "Firefox on Windows" :
                   userAgent.Contains("Edge") ? "Edge on Windows" : "Windows";

        if (userAgent.Contains("Mac"))
            return userAgent.Contains("Chrome") ? "Chrome on macOS" :
                   userAgent.Contains("Safari") ? "Safari on macOS" :
                   userAgent.Contains("Firefox") ? "Firefox on macOS" : "macOS";

        if (userAgent.Contains("Android"))
            return userAgent.Contains("Chrome") ? "Chrome on Android" : "Android";

        if (userAgent.Contains("iPhone") || userAgent.Contains("iPad"))
            return userAgent.Contains("Safari") ? "Safari on iOS" : "iOS";

        return "Unknown Device";
    }

    public async Task<Result<LoginHistoryStatsDto>> GetUserLoginStatsAsync(Guid userId, int days = 30)
    {
        try
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);

            var stats = await context.UserLoginHistories
                .Where(h => h.UserId == userId && h.LoginTime >= cutoffDate)
                .GroupBy(h => 1)
                .Select(g => new LoginHistoryStatsDto
                {
                    TotalAttempts = g.Count(),
                    SuccessfulAttempts = g.Count(x => x.IsSuccessful),
                    FailedAttempts = g.Count(x => !x.IsSuccessful),
                    UniqueDevices = g.Select(x => x.DeviceInfo).Distinct().Count(),
                    UniqueLocations = g.Select(x => x.Location).Distinct().Count(),
                    LastSuccessfulLogin = g.Where(x => x.IsSuccessful).Max(x => (DateTime?)x.LoginTime),
                    LastFailedLogin = g.Where(x => !x.IsSuccessful).Max(x => (DateTime?)x.LoginTime)
                })
                .FirstOrDefaultAsync();

            return Result.Success(stats ?? new LoginHistoryStatsDto());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get login stats for user {UserId}", userId);
            return Result.Failure<LoginHistoryStatsDto>("Failed to get login statistics");
        }
    }


}