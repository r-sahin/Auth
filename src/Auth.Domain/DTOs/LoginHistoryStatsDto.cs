namespace Auth.Domain.DTOs;
public class LoginHistoryStatsDto
{
    public int TotalAttempts { get; set; }
    public int SuccessfulAttempts { get; set; }
    public int FailedAttempts { get; set; }
    public int UniqueDevices { get; set; }
    public int UniqueLocations { get; set; }
    public DateTime? LastSuccessfulLogin { get; set; }
    public DateTime? LastFailedLogin { get; set; }
}
