namespace Auth.Domain.DTOs;
public class TwoFactorStatusDto
{
    public bool IsEmailEnabled { get; set; }
    public bool IsSmsEnabled { get; set; }
    public bool IsAuthenticatorEnabled { get; set; }
    public DateTime? EnabledAt { get; set; }
    public DateTime? LastUsedAt { get; set; }
}
