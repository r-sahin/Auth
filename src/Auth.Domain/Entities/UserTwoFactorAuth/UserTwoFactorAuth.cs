using Auth.Domain.Entities;
using Auth.Domain.Entities.User;

namespace Auth.Domain.Entities.UserTwoFactorAuth;
public class UserTwoFactorAuth : BaseEntity
{
    public Guid UserId { get; set; }
    public bool IsEmailEnabled { get; set; } = false;
    public bool IsSmsEnabled { get; set; } = false;
    public bool IsAuthenticatorEnabled { get; set; } = false;
    public string? AuthenticatorKey { get; set; }
    public string? BackupCodes { get; set; }
    public DateTime? EnabledAt { get; set; }
    public DateTime? LastUsedAt { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
