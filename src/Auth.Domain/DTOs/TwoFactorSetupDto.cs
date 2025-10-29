namespace Auth.Domain.DTOs;
public class TwoFactorSetupDto
{
    public string QrCodeDataUri { get; set; } = string.Empty;
    public string ManualEntryKey { get; set; } = string.Empty;
    public List<string> BackupCodes { get; set; } = new();
}
