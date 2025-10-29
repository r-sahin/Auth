namespace Auth.Domain.Options;
public class AuthSystemOptions
{
    public SessionOptions Session { get; set; } = new();
    public PasswordOptions Password { get; set; } = new();
    public TwoFactorOptions TwoFactor { get; set; } = new();
    public FileUploadOptions FileUpload { get; set; } = new();
}
