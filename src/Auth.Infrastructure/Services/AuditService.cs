using Auth.Applicaton.Services;
using Auth.Domain.Entities.AuditLog;
using Auth.Domain.Entities.SecuritEvent;
using Auth.Infrastructure.Context;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Auth.Infrastructure.Services;
public sealed class AuditService(AppDbContext context, ILogger<AuditService> logger, IUnitOfWork unitOfWork) : IAuditService
{
    public async Task LogAsync(string action, string entityType, string entityId, object? oldValues, object? newValues, Guid? userId = null)
    {
        try
        {
            var auditLog = new AuditLog
            {
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
                UserId = userId ?? default,
                Timestamp = DateTime.UtcNow
            };

            context.AuditLogs.Add(auditLog);
            await unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex)
        {

            logger.LogError(ex, "Failed to log audit entry for {Action} on {EntityType}", action, entityType);
        }
    }

    public async Task LogSecurityEventAsync(string eventType, string description, Guid? userId = null, string? ipAddress = null)
    {
        try
        {
            logger.LogWarning("Security Event: {EventType} - {Description} - User: {UserId} - IP: {IpAddress}",
                eventType, description, userId, ipAddress);

            var securityEvent = new SecurityEvent
            {
                EventType = eventType,
                Description = description,
                UserId = userId ?? default,
                IpAddress = ipAddress,
                Timestamp = DateTime.UtcNow
            };

            context.SecurityEvents.Add(securityEvent);
            await unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to log security event: {EventType}", eventType);
        }
    }
}
