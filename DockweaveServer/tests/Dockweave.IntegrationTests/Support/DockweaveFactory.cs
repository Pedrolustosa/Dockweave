using Dockweave.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Dockweave.IntegrationTests.Support;

public sealed class DockweaveFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@dockweave.local";
    public const string AdminPassword = "Admin#12345a";
    public const string SeedUserEmail = "user@dockweave.local";
    public const string SeedUserPassword = "User#12345a";

    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"dockweave-tests-{Guid.NewGuid():N}.db");
    private readonly IReadOnlyDictionary<string, string> _overrides;

    public DockweaveFactory() : this(new Dictionary<string, string>())
    {
    }

    public DockweaveFactory(IReadOnlyDictionary<string, string> overrides)
    {
        _overrides = overrides;
    }

    public CapturingEmailSender Emails { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        var settings = new Dictionary<string, string>
        {
            ["Jwt:Secret"] = "integration-tests-secret-integration-tests-secret-0123456789",
            ["ConnectionStrings:Default"] = $"Data Source={_databasePath}",
            ["Seed:Admin:Password"] = AdminPassword,
            ["Seed:User:Password"] = SeedUserPassword,
            ["Routing:ApiKey"] = "",
            ["RateLimiting:LoginPermitLimit"] = "100",
            ["RateLimiting:LoginIpPermitLimit"] = "1000",
            ["RateLimiting:RegisterPermitLimit"] = "1000",
            ["RateLimiting:ApiPermitLimit"] = "100000"
        };

        foreach (var (key, value) in _overrides)
        {
            settings[key] = value;
        }

        foreach (var (key, value) in settings)
        {
            builder.UseSetting(key, value);
        }

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(Emails);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
        {
            return;
        }

        SqliteConnection.ClearAllPools();
        try
        {
            File.Delete(_databasePath);
        }
        catch (IOException)
        {
        }
    }
}
