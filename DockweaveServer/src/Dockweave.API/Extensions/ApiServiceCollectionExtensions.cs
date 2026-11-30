using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Dockweave.API.Errors;
using Dockweave.API.Filters;
using Dockweave.API.Hubs;
using Dockweave.API.OpenApi;
using Dockweave.API.Services;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Settings;
using Dockweave.Domain.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Dockweave.API.Extensions;

public static class ApiServiceCollectionExtensions
{
    public const string CorsPolicyName = "Client";
    public const string HubPath = "/hubs/notifications";

    public static IServiceCollection AddDockweaveApi(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();

        services
            .AddControllers(options =>
            {
                options.Filters.Add<InvalidRequestFilter>();
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            })
            .ConfigureApiBehaviorOptions(options => options.SuppressModelStateInvalidFilter = true)
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                var problem = context.ProblemDetails;
                problem.Extensions["traceId"] = System.Diagnostics.Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;

                if (!problem.Extensions.ContainsKey("code"))
                {
                    problem.Extensions["code"] = ProblemCodes.FromStatus(problem.Status);
                }
            };
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        });

        AddAuthentication(services);
        AddAuthorizationPolicies(services);
        AddCors(services);
        AddRateLimiting(services);

        services.AddSignalR();
        services.AddSingleton<IUserIdProvider, SubUserIdProvider>();
        services.AddScoped<INotificationPublisher, SignalRNotificationPublisher>();

        services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

        return services;
    }

    private static void AddAuthentication(IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
                    NameClaimType = "name",
                    RoleClaimType = "role",
                    ClockSkew = TimeSpan.FromSeconds(30)
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(token) && context.HttpContext.Request.Path.StartsWithSegments(HubPath))
                        {
                            context.Token = token;
                        }

                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        var validator = context.HttpContext.RequestServices.GetRequiredService<IUserSessionValidator>();
                        var subject = context.Principal?.FindFirst("sub")?.Value;

                        if (!Guid.TryParse(subject, out var userId)
                            || !await validator.IsSessionValidAsync(userId, context.HttpContext.RequestAborted))
                        {
                            context.Fail("session_invalid");
                        }
                    }
                };
            });
    }

    private static void AddAuthorizationPolicies(IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            foreach (var permission in AppPermissions.All)
            {
                options.AddPolicy(permission, policy => policy
                    .RequireAuthenticatedUser()
                    .RequireClaim(AppPermissions.ClaimType, permission));
            }
        });
    }

    private static void AddCors(IServiceCollection services)
    {
        services.AddCors();
        services.AddOptions<CorsOptions>()
            .Configure<IOptions<ClientSettings>>((options, client) =>
            {
                options.AddPolicy(CorsPolicyName, policy => policy
                    .WithOrigins(client.Value.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()
                    .WithExposedHeaders("Retry-After"));
            });
    }

    private static void AddRateLimiting(IServiceCollection services)
    {
        services.AddRateLimiter(_ => { });
        services.AddOptions<RateLimiterOptions>()
            .Configure<IOptions<RateLimitingSettings>>((options, settingsOptions) =>
            {
                var settings = settingsOptions.Value;

                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (context, _) =>
                {
                    var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var delay)
                        ? (int)Math.Ceiling(delay.TotalSeconds)
                        : 60;

                    await ProblemResponseWriter.WriteAsync(context.HttpContext, 429, "too_many_requests", retryAfterSeconds: retryAfter);
                };

                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                    RateLimitPartition.GetFixedWindowLimiter(ClientKey(context), _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = settings.ApiPermitLimit,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));

                options.AddPolicy("register", context =>
                    RateLimitPartition.GetFixedWindowLimiter(ClientKey(context), _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = settings.RegisterPermitLimit,
                        Window = TimeSpan.FromMinutes(settings.RegisterWindowMinutes),
                        QueueLimit = 0
                    }));

                options.AddPolicy("resend", context =>
                    RateLimitPartition.GetFixedWindowLimiter(ClientKey(context), _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = settings.RegisterPermitLimit,
                        Window = TimeSpan.FromMinutes(settings.RegisterWindowMinutes),
                        QueueLimit = 0
                    }));
            });
    }

    private static string ClientKey(HttpContext context)
    {
        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
