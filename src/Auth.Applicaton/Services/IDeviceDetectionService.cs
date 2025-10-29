namespace Auth.Applicaton.Services;
public interface IDeviceDetectionService
{
    DeviceInfo ParseUserAgent(string userAgent);
    Task<LocationInfo> GetLocationFromIpAsync(string ipAddress);

}
public class DeviceInfo
{
    public string DeviceType { get; set; } = string.Empty;
    public string Browser { get; set; } = string.Empty;
    public string OS { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{Browser} on {OS}";
    }
}

public class LocationInfo
{
    public string Country { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{City}, {Region}, {Country}";
    }
}

public class IpApiResponse
{
    public string? Status { get; set; }
    public string? Country { get; set; }
    public string? RegionName { get; set; }
    public string? City { get; set; }
}