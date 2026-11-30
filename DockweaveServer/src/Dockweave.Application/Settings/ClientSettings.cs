namespace Dockweave.Application.Settings;

public sealed class ClientSettings
{
    public const string SectionName = "Client";

    public string BaseUrl { get; set; } = "http://localhost:4200";
    public string[] AllowedOrigins { get; set; } = ["http://localhost:4200"];
}
