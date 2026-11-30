using Dockweave.Application.Common;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Settings;
using Dockweave.Infrastructure.Email;
using Dockweave.Infrastructure.Http;
using Dockweave.Infrastructure.Identity;
using Dockweave.Infrastructure.Location;
using Dockweave.Infrastructure.Location.Geocoding;
using Dockweave.Infrastructure.Location.Routing;
using Dockweave.Infrastructure.Persistence;
using Dockweave.Infrastructure.RateLimiting;
using Dockweave.Infrastructure.Seeding;
using Dockweave.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Dockweave.IoC;

public static class DockweaveServiceCollectionExtensions
{
    public static IServiceCollection AddDockweaveCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddMemoryCache();

        AddSettings(services, configuration);
        AddApplication(services);
        AddPersistence(services);
        AddIdentity(services);
        AddServices(services);
        AddExternalHttp(services);
        AddLocation(services);

        return services;
    }

    private static void AddSettings(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(sp => new ProjectSettings
        {
            Name = sp.GetRequiredService<IConfiguration>()["Project"] ?? "Dockweave"
        });

        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .Validate(
                s => !string.IsNullOrWhiteSpace(s.Secret) && s.Secret.Length >= JwtSettings.MinimumSecretLength,
                "Jwt:Secret is missing or shorter than 32 characters. Set it with: dotnet user-secrets set \"Jwt:Secret\" \"<random-64-chars>\" --project src/Dockweave.API, or with the Jwt__Secret environment variable.")
            .ValidateOnStart();

        services.Configure<ClientSettings>(configuration.GetSection(ClientSettings.SectionName));
        services.Configure<AccountSettings>(configuration.GetSection(AccountSettings.SectionName));
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.Configure<SeedSettings>(configuration.GetSection(SeedSettings.SectionName));
        services.Configure<RateLimitingSettings>(configuration.GetSection(RateLimitingSettings.SectionName));
        services.Configure<BrasilApiSettings>(configuration.GetSection(BrasilApiSettings.SectionName));
        services.Configure<IbgeSettings>(configuration.GetSection(IbgeSettings.SectionName));
        services.Configure<RoutingSettings>(configuration.GetSection(RoutingSettings.SectionName));
    }

    private static void AddApplication(IServiceCollection services)
    {
        var assembly = typeof(Dispatcher).Assembly;

        services.AddScoped<IDispatcher, Dispatcher>();
        services.AddValidatorsFromAssembly(assembly);

        var handlers = assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false });
        foreach (var handler in handlers)
        {
            var contracts = handler.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

            foreach (var contract in contracts)
            {
                services.AddScoped(contract, handler);
            }
        }
    }

    private static void AddPersistence(IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("Default") ?? "Data Source=dockweave.db";
            options.UseSqlite(connectionString);
        });

        services.AddScoped<IdentitySeeder>();
        services.AddHostedService<DatabaseInitializer>();
    }

    private static void AddIdentity(IServiceCollection services)
    {
        services.AddDataProtection().SetApplicationName("Dockweave");

        services.AddOptions<KeyManagementOptions>()
            .Configure<IConfiguration, ILoggerFactory>((options, configuration, loggerFactory) =>
            {
                var path = configuration["DataProtection:KeysPath"];
                if (string.IsNullOrWhiteSpace(path))
                {
                    return;
                }

                Directory.CreateDirectory(path);
                options.XmlRepository = new FileSystemXmlRepository(new DirectoryInfo(path), loggerFactory);
            });

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddOptions<DataProtectionTokenProviderOptions>()
            .Configure<IOptions<AccountSettings>>((options, account) =>
            {
                options.TokenLifespan = TimeSpan.FromHours(account.Value.ConfirmationTokenLifespanHours);
            });
    }

    private static void AddServices(IServiceCollection services)
    {
        services.AddScoped<PermissionResolver>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserSessionValidator, UserSessionValidator>();
        services.AddSingleton<ILoginAttemptLimiter, LoginAttemptLimiter>();
        services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();

        services.AddScoped<IEmailSender>(sp =>
        {
            var provider = sp.GetRequiredService<IOptions<EmailSettings>>().Value.Provider;
            return string.Equals(provider, "Smtp", StringComparison.OrdinalIgnoreCase)
                ? ActivatorUtilities.CreateInstance<SmtpEmailSender>(sp)
                : ActivatorUtilities.CreateInstance<LogEmailSender>(sp);
        });
    }

    private static void AddExternalHttp(IServiceCollection services)
    {
        services.AddHttpClient(HttpClientNames.BrasilApi, (sp, client) =>
            Configure(client, sp, sp.GetRequiredService<IOptions<BrasilApiSettings>>().Value.BaseUrl,
                sp.GetRequiredService<IOptions<BrasilApiSettings>>().Value.TimeoutSeconds));

        services.AddHttpClient(HttpClientNames.Ibge, (sp, client) =>
            Configure(client, sp, sp.GetRequiredService<IOptions<IbgeSettings>>().Value.BaseUrl,
                sp.GetRequiredService<IOptions<IbgeSettings>>().Value.TimeoutSeconds));

        services.AddHttpClient(HttpClientNames.Nominatim, (sp, client) =>
            Configure(client, sp, sp.GetRequiredService<IOptions<RoutingSettings>>().Value.GeocodingFallbackBaseUrl,
                sp.GetRequiredService<IOptions<RoutingSettings>>().Value.TimeoutSeconds));

        services.AddHttpClient(HttpClientNames.OpenRouteService, (sp, client) =>
            Configure(client, sp, sp.GetRequiredService<IOptions<RoutingSettings>>().Value.BaseUrl,
                sp.GetRequiredService<IOptions<RoutingSettings>>().Value.TimeoutSeconds));

        services.AddHttpClient(HttpClientNames.Osrm, (sp, client) =>
            Configure(client, sp, null, sp.GetRequiredService<IOptions<RoutingSettings>>().Value.TimeoutSeconds));
    }

    private static void Configure(HttpClient client, IServiceProvider sp, string? baseUrl, int timeoutSeconds)
    {
        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            client.BaseAddress = baseUrl.ToBaseUri();
        }

        client.Timeout = TimeSpan.FromSeconds(Math.Max(timeoutSeconds, 1));
        client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgentBuilder.Build(sp.GetRequiredService<ProjectSettings>()));
    }

    private static void AddLocation(IServiceCollection services)
    {
        services.AddScoped<IPostalCodeLookup, BrasilApiPostalCodeLookup>();
        services.AddScoped<IIbgeLocalityService, IbgeLocalityService>();

        services.AddScoped<IGeocodingService>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<RoutingSettings>>().Value;
            var environment = sp.GetRequiredService<IHostEnvironment>();

            if (!string.IsNullOrWhiteSpace(settings.ApiKey))
            {
                return ActivatorUtilities.CreateInstance<OpenRouteServiceGeocodingService>(sp);
            }

            return environment.IsEnvironment("Testing")
                ? ActivatorUtilities.CreateInstance<DemoGeocodingService>(sp)
                : ActivatorUtilities.CreateInstance<NominatimGeocodingService>(sp);
        });

        services.AddScoped<IRoutingService>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<RoutingSettings>>().Value;
            var environment = sp.GetRequiredService<IHostEnvironment>();

            if (!string.IsNullOrWhiteSpace(settings.ApiKey))
            {
                return ActivatorUtilities.CreateInstance<OpenRouteServiceRoutingService>(sp);
            }

            return environment.IsEnvironment("Testing")
                ? ActivatorUtilities.CreateInstance<DemoRoutingService>(sp)
                : ActivatorUtilities.CreateInstance<OsrmRoutingService>(sp);
        });
    }
}
