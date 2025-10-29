namespace Auth.Domain.DTOs;
public class SessionDto
{
    public Guid Id { get; set; }
    public string DeviceInfo { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime LastActivity { get; set; }
    public bool IsCurrent { get; set; }
}
