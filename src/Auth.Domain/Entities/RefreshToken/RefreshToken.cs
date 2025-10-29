using Auth.Domain.Entities.User;

namespace Auth.Domain.Entities.RefreshToken;
public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime Expires { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;

    public AppUser User { get; set; } = null!;
}
