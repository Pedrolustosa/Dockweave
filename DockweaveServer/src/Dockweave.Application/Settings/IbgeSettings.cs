namespace Dockweave.Application.Settings;

public sealed class IbgeSettings
{
    public const string SectionName = "Ibge";

    public string BaseUrl { get; set; } = "https://servicodados.ibge.gov.br/";
    public int TimeoutSeconds { get; set; } = 10;
    public int CacheHours { get; set; } = 24;
}
