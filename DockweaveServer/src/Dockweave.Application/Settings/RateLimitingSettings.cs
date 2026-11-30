namespace Dockweave.Application.Settings;

public sealed class RateLimitingSettings
{
    public const string SectionName = "RateLimiting";

    public int LoginPermitLimit { get; set; } = 3;
    public int LoginWindowMinutes { get; set; } = 5;
    public int LoginIpPermitLimit { get; set; } = 20;
    public int RegisterPermitLimit { get; set; } = 5;
    public int RegisterWindowMinutes { get; set; } = 10;
    public int ApiPermitLimit { get; set; } = 300;
}
