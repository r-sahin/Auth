using Auth.Applicaton.Services;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Auth.Infrastructure.Services;
public sealed class DeviceDetectionService(IHttpClientFactory httpClientFactory, ILogger<DeviceDetectionService> logger) : IDeviceDetectionService
{
    public async Task<LocationInfo> GetLocationFromIpAsync(string ipAddress)
    {
        try
        {
            if (ipAddress == "127.0.0.1" || ipAddress == "::1" || ipAddress.StartsWith("192.168.")
                || ipAddress.StartsWith("10.") || ipAddress.StartsWith("172."))
            {
                return new LocationInfo { Country = "Local", City = "Local", Region = "Local" };
            }

            using var client = httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            var response = await client.GetStringAsync($"http://ip-api.com/json/{ipAddress}");
            var locationData = JsonSerializer.Deserialize<IpApiResponse>(response);

            if (locationData?.Status == "success")
            {
                return new LocationInfo
                {
                    Country = locationData.Country ?? "Unknown",
                    Region = locationData.RegionName ?? "Unknown",
                    City = locationData.City ?? "Unknown"
                };
            }
        }
        catch (Exception ex)
        {

            logger.LogWarning(ex, "Failed to get location for IP {IpAddress}", ipAddress);
        }

        return new LocationInfo { Country = "Unknown", Region = "Unknown", City = "Unknown" };
    }

    public DeviceInfo ParseUserAgent(string userAgent)
    {
        if (string.IsNullOrEmpty(userAgent))
            return new DeviceInfo { Browser = "Unknown", DeviceType = "Unknown", OS = "Unknow" };

        var device = new DeviceInfo();

        if (userAgent.Contains("Windows NT 10.0")) device.OS = "Windows 10";
        else if (userAgent.Contains("Windows NT 6.3")) device.OS = "Windows 8.1";
        else if (userAgent.Contains("Windows NT 6.2")) device.OS = "Windows 8";
        else if (userAgent.Contains("Windows NT 6.1")) device.OS = "Windows 7";
        else if (userAgent.Contains("Windows")) device.OS = "Windows";
        else if (userAgent.Contains("Mac OS X")) device.OS = "macOS";
        else if (userAgent.Contains("Android")) device.OS = "Android";
        else if (userAgent.Contains("iPhone") || userAgent.Contains("iPad")) device.OS = "iOS";
        else if (userAgent.Contains("Linux")) device.OS = "Linux";
        else device.OS = "Unknown";


        if (userAgent.Contains("Edg/")) device.Browser = "Microsoft Edge";
        else if (userAgent.Contains("Chrome/")) device.Browser = "Chrome";
        else if (userAgent.Contains("Firefox/")) device.Browser = "Firefox";
        else if (userAgent.Contains("Safari/") && !userAgent.Contains("Chrome")) device.Browser = "Safari";
        else if (userAgent.Contains("Opera")) device.Browser = "Opera";
        else device.Browser = "Unknown";

        if (userAgent.Contains("Mobile") || userAgent.Contains("Android")) device.DeviceType = "Mobile";
        else if (userAgent.Contains("Tablet") || userAgent.Contains("iPad")) device.DeviceType = "Tablet";
        else device.DeviceType = "Desktop";

        return device;
    }
}
