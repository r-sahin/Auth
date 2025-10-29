namespace Auth.Domain.Options;

public class PasswordOptions
{
    public TimeSpan ResetTokenExpiry { get; set; } = TimeSpan.FromMinutes(15);
    public int MinLength { get; set; } = 8;
    public bool RequireUppercase { get; set; } = true;
    public bool RequireLowercase { get; set; } = true;
    public bool RequireDigit { get; set; } = true;
    public bool RequireSpecialCharacter { get; set; } = true;
}
