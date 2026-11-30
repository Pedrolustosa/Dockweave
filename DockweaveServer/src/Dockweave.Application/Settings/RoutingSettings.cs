namespace Dockweave.Application.Settings;

public sealed class RoutingSettings
{
    public const string SectionName = "Routing";

    public string BaseUrl { get; set; } = "https://api.openrouteservice.org/";
    public string ApiKey { get; set; } = string.Empty;
    public string GeocodingFallbackBaseUrl { get; set; } = "https://nominatim.openstreetmap.org/";
    public string RoutingFallbackBaseUrl { get; set; } = "https://router.project-osrm.org/";
    public string[] RoutingFallbackBaseUrls { get; set; } = [];
    public int TimeoutSeconds { get; set; } = 15;
}
