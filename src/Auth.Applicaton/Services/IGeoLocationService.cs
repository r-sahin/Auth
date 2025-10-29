namespace Auth.Applicaton.Services;
public interface IGeoLocationService
{
    Task<string> GetLocationFromIpAsync(string ipAddress);
}
