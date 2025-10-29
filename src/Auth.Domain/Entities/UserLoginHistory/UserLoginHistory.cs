using Auth.Domain.Entities.User;

namespace Auth.Domain.Entities.UserLoginHistory;
public class UserLoginHistory : BaseEntity
{
    public Guid UserId { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public string DeviceInfo { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; } = DateTime.UtcNow;
    public bool IsSuccessful { get; set; }
    public string? FailureReason { get; set; }
    public Guid? SessionId { get; set; }

    public virtual AppUser User { get; set; } = null!;
    public virtual UserSession.UserSession? Session { get; set; }
}
