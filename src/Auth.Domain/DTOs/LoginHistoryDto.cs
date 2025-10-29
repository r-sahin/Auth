namespace Auth.Domain.DTOs;
public class LoginHistoryDto
{
    public Guid Id { get; set; }
    public string DeviceInfo { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; }
    public bool IsSuccessful { get; set; }
    public string? FailureReason { get; set; }
}
