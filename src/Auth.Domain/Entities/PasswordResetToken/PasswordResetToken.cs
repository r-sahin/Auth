using Auth.Domain.Entities;
using Auth.Domain.Entities.User;

namespace Auth.Domain.Entities.PasswordResetToken;
public class PasswordResetToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime? UsedAt { get; set; }
    public string IpAddress { get; set; } = string.Empty;

    public virtual AppUser User { get; set; } = null!;
}
