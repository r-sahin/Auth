namespace Auth.Domain.Options;

public class SessionOptions
{
    public int MaxConcurrentSessions { get; set; } = 3;
    public TimeSpan SessionTimeout { get; set; } = TimeSpan.FromDays(30);
    public TimeSpan InactivityTimeout { get; set; } = TimeSpan.FromHours(24);
}
