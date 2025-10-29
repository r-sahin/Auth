namespace Auth.Domain.Options;

public class TwoFactorOptions
{
    public string Issuer { get; set; } = "AuthSystem";
    public int CodeLength { get; set; } = 6;
    public int TimeStep { get; set; } = 30;
    public int BackupCodesCount { get; set; } = 10;
}
