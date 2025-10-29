using Auth.Domain.Entities.User;

namespace Auth.Domain.Entities.AuditLog;
public class AuditLog
{
    public Guid Id { get; set; }
    public string Action { get; set; } = null!;
    public string EntityId { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public string OldValues { get; set; } = null!;
    public string NewValues { get; set; } = null!;
    public Guid UserId { get; set; }
    public DateTime Timestamp { get; set; }

    public virtual AppUser AppUser { get; set; }
}
