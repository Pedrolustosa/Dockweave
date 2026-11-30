using System.Security.Claims;
using Dockweave.Application.Settings;
using Dockweave.Domain.Constants;
using Dockweave.Infrastructure.Identity;
using Dockweave.Infrastructure.Persistence;
using Dockweave.Infrastructure.Seeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Dockweave.UnitTests.Seeding;

public class IdentitySeederTests
{
    private static ServiceProvider Build(string adminPassword = "Admin#12345a", string userPassword = "User#12345a")
    {
        var databaseName = Guid.NewGuid().ToString();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(TimeProvider.System);
        services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(databaseName));
        services.AddIdentityCore<ApplicationUser>(o =>
            {
                o.Password.RequiredLength = 8;
                o.Password.RequireNonAlphanumeric = false;
                o.User.RequireUniqueEmail = true;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<AppDbContext>();
        services.Configure<SeedSettings>(s =>
        {
            s.Admin = new SeedUserSettings { Email = "admin@test.local", DisplayName = "Admin", Password = adminPassword };
            s.User = new SeedUserSettings { Email = "user@test.local", DisplayName = "User", Password = userPassword };
        });
        services.AddScoped<IdentitySeeder>();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task Seed_RunTwice_IsIdempotent()
    {
        using var provider = Build();
        using var scope = provider.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();

        await seeder.SeedAsync(CancellationToken.None);
        await seeder.SeedAsync(CancellationToken.None);

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(2, await db.Roles.CountAsync());
        Assert.Equal(2, await db.Users.CountAsync());
        Assert.All(await db.Users.ToListAsync(), u => Assert.True(u.EmailConfirmed));
    }

    [Fact]
    public async Task Seed_AdminRole_ReceivesAllPermissions()
    {
        using var provider = Build();
        using var scope = provider.CreateScope();

        await scope.ServiceProvider.GetRequiredService<IdentitySeeder>().SeedAsync(CancellationToken.None);

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var admin = await roles.FindByNameAsync(AppRoles.Admin);
        var claims = await roles.GetClaimsAsync(admin!);
        Assert.Equal(AppPermissions.All.Count, claims.Count(c => c.Type == AppPermissions.ClaimType));
    }

    [Fact]
    public async Task Seed_EmptyPassword_DoesNotCreateUser()
    {
        using var provider = Build(adminPassword: "");
        using var scope = provider.CreateScope();

        await scope.ServiceProvider.GetRequiredService<IdentitySeeder>().SeedAsync(CancellationToken.None);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        Assert.Null(await users.FindByEmailAsync("admin@test.local"));
        Assert.NotNull(await users.FindByEmailAsync("user@test.local"));
    }

    [Fact]
    public async Task Seed_ExistingRole_DoesNotResyncPermissions()
    {
        using var provider = Build();
        using var scope = provider.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
        await seeder.SeedAsync(CancellationToken.None);

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userRole = await roles.FindByNameAsync(AppRoles.User);
        await roles.RemoveClaimAsync(userRole!, new Claim(AppPermissions.ClaimType, AppPermissions.LocationRoute));

        await seeder.SeedAsync(CancellationToken.None);

        var claims = await roles.GetClaimsAsync(userRole!);
        Assert.DoesNotContain(claims, c => c.Value == AppPermissions.LocationRoute);
    }
}
