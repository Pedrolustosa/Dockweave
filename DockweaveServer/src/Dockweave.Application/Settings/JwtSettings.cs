namespace Dockweave.Application.Settings;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";
    public const int MinimumSecretLength = 32;

    public string Issuer { get; set; } = "Dockweave";
    public string Audience { get; set; } = "Dockweave";
    public string Secret { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}
