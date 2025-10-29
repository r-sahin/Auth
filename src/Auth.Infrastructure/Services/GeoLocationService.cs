using Auth.Applicaton.Services;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Auth.Infrastructure.Services;
public sealed class GeoLocationService(HttpClient httpClient, ILogger<GeoLocationService> logger) : IGeoLocationService
{
    public async Task<string> GetLocationFromIpAsync(string ipAddress)
    {
        if (string.IsNullOrEmpty(ipAddress) || ipAddress == "::1" || ipAddress.StartsWith("192.168.") || ipAddress.StartsWith("127."))
        {
            return "Local Network";
        }

        try
        {
            var response = await httpClient.GetStringAsync($"https://ipapi.co/{ipAddress}/json/");
            var data = JsonSerializer.Deserialize<JsonElement>(response);

            var city = data.TryGetProperty("city", out var cityProp) ? cityProp.GetString() : "";
            var country = data.TryGetProperty("country_name", out var countryProp) ? countryProp.GetString() : "";

            if (!string.IsNullOrEmpty(city) && !string.IsNullOrEmpty(country))
            {
                return $"{city}, {country}";
            }
            return !string.IsNullOrEmpty(country) ? country : "Unknown Location";
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to get location for IP {IpAddress}", ipAddress);
            return "Unknwon Location";
        }
    }
}
