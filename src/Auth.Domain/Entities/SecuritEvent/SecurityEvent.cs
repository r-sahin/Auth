namespace Auth.Domain.Entities.SecuritEvent;
public class SecurityEvent
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = null!;
    public string Description { get; set; } = null!;
    public Guid UserId { get; set; }
    public string IpAddress { get; set; } = null!;
    public DateTime Timestamp { get; set; }
}
