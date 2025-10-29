using Auth.Applicaton.Services;
using Auth.Domain.DTOs;
using Auth.Domain.Entities.User;
using Auth.Domain.Entities.UserSession;
using Auth.Domain.Results;
using Auth.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace Auth.Infrastructure.Services;
public class SessionService(AppDbContext context, IOptions<Domain.Options.SessionOptions> options, ILogger<SessionService> logger, IUnitOfWork unitOfWork, IGeoLocationService geoLocationService) : ISessionService
{
    public async Task CleanupExpiredSessionsAsync()
    {
        try
        {
            var expiredSessions = await context.UserSessions.Where(x => !x.IsRevoked && x.ExpiresAt < DateTime.UtcNow).ToListAsync();

            foreach (var item in expiredSessions)
            {
                item.IsRevoked = true;
                item.RevokedAt = DateTime.UtcNow;
                item.RevokedReason = "Expired";
            }

            await unitOfWork.SaveChangesAsync();
            logger.LogInformation("Cleaned up {Count} expired sessions", expiredSessions.Count);
        }
        catch (Exception ex)
        {

            logger.LogError(ex, "Failed to cleanup expired sessions");
        }
    }

    public async Task<Result<SessionDto>> CreateSessionAsync(AppUser user, string ipAddress, string userAgent)
    {
        try
        {
            await CleanupUserSessionsAsync(user.Id);

            var sessionToken = GenerateSecureToken();
            var refreshToken = GenerateSecureToken();
            var deviceInfo = ExtractDeviceInfo(userAgent);
            var location = await geoLocationService.GetLocationFromIpAsync(ipAddress);

            var session = new UserSession
            {
                UserId = user.Id,
                SessionToken = sessionToken,
                RefreshToken = refreshToken,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                DeviceInfo = deviceInfo,
                Location = location,
                LastActivity = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.Add(options.Value.SessionTimeout)
            };

            context.UserSessions.Add(session);
            await unitOfWork.SaveChangesAsync();

            return Result.Success(new SessionDto
            {
                Id = session.Id,
                DeviceInfo = session.DeviceInfo,
                IpAddress = session.IpAddress,
                Location = session.Location,
                LastActivity = session.LastActivity,
                IsCurrent = true
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create session for user {UserId}", user.Id);
            return Result.Failure<SessionDto>("Failed to create session");
        }
    }

    public async Task<Result<List<SessionDto>>> GetUserActiveSessionsAsync(Guid userId)
    {
        try
        {
            var sessions = await context.UserSessions
                .Where(x => x.UserId == userId && !x.IsRevoked && x.ExpiresAt < DateTime.UtcNow)
                .OrderByDescending(x => x.LastActivity)
                .Select(x => new SessionDto
                {
                    Id = x.Id,
                    DeviceInfo = x.DeviceInfo,
                    IpAddress = x.IpAddress,
                    IsCurrent = false,
                    LastActivity = x.LastActivity,
                    Location = x.Location
                }).ToListAsync();

            return Result.Success(sessions);
        }
        catch (Exception ex)
        {

            logger.LogError(ex, "Failed to get active sessions for user {UserId}", userId);
            return Result.Failure<List<SessionDto>>("Failed to get active sessions");
        }
    }

    public async Task<Result> RevokeAllUserSessionsAsync(Guid userId, string reason, string? revokedBy = null)
    {
        try
        {
            var sessions = await context.UserSessions
                .Where(s => s.UserId == userId && !s.IsRevoked)
                .ToListAsync();

            foreach (var session in sessions)
            {
                session.IsRevoked = true;
                session.RevokedReason = reason;
                session.RevokedAt = DateTime.UtcNow;
                session.RevokedBy = revokedBy;
            }

            await unitOfWork.SaveChangesAsync();

            logger.LogInformation("All sessions for user {UserId} revoked. Reason: {Reason}", userId, reason);
            return Result.Success($"{sessions.Count} sessions revoked successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to revoke all sessions for user {UserId}", userId);
            return Result.Failure("Failed to revoke sessions");
        }
    }

    public async Task<Result> RevokeSessionAsync(Guid sessionId, string reason, string? revokedBy = null)
    {
        try
        {
            var session = await context.UserSessions.FirstOrDefaultAsync(s => s.Id == sessionId && !s.IsRevoked);
            if (session == null)
                return Result.Failure("Session not found");

            session.IsRevoked = true;
            session.RevokedReason = reason;
            session.RevokedAt = DateTime.UtcNow;
            session.RevokedBy = revokedBy;

            await context.SaveChangesAsync();

            logger.LogInformation("Session {SessionId} revoked. Reason: {Reason}", sessionId, reason);
            return Result.Success("Session revoked successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to revoke session {SessionId}", sessionId);
            return Result.Failure("Failed to revoke session");
        }
    }

    public async Task<Result> UpdateSessionActivityAsync(string sessionToken)
    {
        try
        {
            var session = await context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionToken == sessionToken && !s.IsRevoked);

            if (session != null)
            {
                session.LastActivity = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to update session activity {SessionToken}", sessionToken);
            return Result.Failure("Failed to update session activity");
        }
    }

    public async Task<Result> ValidateSessionAsync(string sessionToken)
    {
        try
        {
            var session = await context.UserSessions.FirstOrDefaultAsync(x => x.SessionToken == sessionToken);
            if (session is null)
                return Result.Failure("Session bulunamadı!");

            if (session.ExpiresAt < DateTime.UtcNow)
            {
                session.IsRevoked = true;
                session.RevokedReason = "Expired";
                session.RevokedAt = DateTime.UtcNow;
                await unitOfWork.SaveChangesAsync();
                return Result.Failure("Session süresi doldu!");
            }

            if (session.LastActivity.Add(options.Value.InactivityTimeout) < DateTime.UtcNow)
            {
                session.IsRevoked = true;
                session.RevokedReason = "Inactive";
                session.RevokedAt = DateTime.UtcNow;
                await unitOfWork.SaveChangesAsync();
                return Result.Failure("Session aktif değil!");

            }
            return Result.Success("Session geçerli!");
        }
        catch (Exception ex)
        {

            logger.LogError(ex, "Failed to validate session {SessionToken}", sessionToken);
            return Result.Failure("Failed to validate session");
        }
    }

    private async Task CleanupUserSessionsAsync(Guid userId)
    {
        var activeSessions = await context.UserSessions
            .Where(s => s.UserId == userId && !s.IsRevoked && s.ExpiresAt > DateTime.UtcNow)
            .OrderBy(s => s.LastActivity)
            .ToListAsync();

        if (activeSessions.Count >= options.Value.MaxConcurrentSessions)
        {
            var sessionsToRevoke = activeSessions
                .Take(activeSessions.Count - options.Value.MaxConcurrentSessions + 1)
                .ToList();

            foreach (var session in sessionsToRevoke)
            {
                session.IsRevoked = true;
                session.RevokedReason = "Max concurrent sessions exceeded";
                session.RevokedAt = DateTime.UtcNow;
            }

            await context.SaveChangesAsync();
        }
    }

    private static string GenerateSecureToken()
    {
        var randomBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    private static string ExtractDeviceInfo(string userAgent)
    {

        if (userAgent.Contains("Chrome"))
            return "Chrome Browser";
        if (userAgent.Contains("Firefox"))
            return "Firefox Browser";
        if (userAgent.Contains("Safari"))
            return "Safari Browser";
        if (userAgent.Contains("Edge"))
            return "Edge Browser";

        return "Unknown Device";
    }

    private static async Task<string> GetLocationFromIpAsync(string ipAddress)
    {
        await Task.Delay(1);
        return "Unknown Location";
    }
}