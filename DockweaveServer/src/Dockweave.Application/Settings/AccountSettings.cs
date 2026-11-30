namespace Dockweave.Application.Settings;

public sealed class AccountSettings
{
    public const string SectionName = "Account";

    public int ConfirmationTokenLifespanHours { get; set; } = 24;
    public int ResendMinIntervalSeconds { get; set; } = 60;
}
