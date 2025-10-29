namespace Auth.Applicaton.Services;
public interface IAuditService
{
    Task LogAsync(string action, string entityType, string entityId, object? oldValues, object? newValues, Guid? userId = null);
    Task LogSecurityEventAsync(string eventType, string description, Guid? userId = null, string? ipAddress = null);
}
