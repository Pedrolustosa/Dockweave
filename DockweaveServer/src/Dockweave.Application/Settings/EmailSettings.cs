namespace Dockweave.Application.Settings;

public sealed class EmailSettings
{
    public const string SectionName = "Email";

    public string Provider { get; set; } = "Log";
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string User { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string From { get; set; } = "no-reply@dockweave.local";
    public bool EnableSsl { get; set; } = true;
}
