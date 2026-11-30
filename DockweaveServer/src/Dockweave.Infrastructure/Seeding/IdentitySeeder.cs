using System.Security.Claims;
using Dockweave.Application.Settings;
using Dockweave.Domain.Constants;
using Dockweave.Domain.Enums;
using Dockweave.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Dockweave.Infrastructure.Seeding;

public sealed class IdentitySeeder(
    RoleManager<ApplicationRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IOptions<SeedSettings> seedOptions,
    TimeProvider timeProvider,
    ILogger<IdentitySeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await EnsureRoleAsync(AppRoles.Admin, AppPermissions.All);
        await EnsureRoleAsync(AppRoles.User, AppPermissions.DefaultUser);

        var seed = seedOptions.Value;
        await EnsureUserAsync(seed.Admin, AppRoles.Admin);
        await EnsureUserAsync(seed.User, AppRoles.User);
    }

    private async Task EnsureRoleAsync(string roleName, IReadOnlyList<string> permissions)
    {
        if (await roleManager.RoleExistsAsync(roleName))
        {
            return;
        }

        var role = new ApplicationRole(roleName) { Id = Guid.NewGuid() };
        var created = await roleManager.CreateAsync(role);
        if (!created.Succeeded)
        {
            throw new InvalidOperationException($"Could not create role {roleName}: {string.Join(", ", created.Errors.Select(e => e.Code))}");
        }

        foreach (var permission in permissions)
        {
            await roleManager.AddClaimAsync(role, new Claim(AppPermissions.ClaimType, permission));
        }
    }

    private async Task EnsureUserAsync(SeedUserSettings settings, string roleName)
    {
        if (string.IsNullOrWhiteSpace(settings.Email) || string.IsNullOrWhiteSpace(settings.Password))
        {
            logger.LogWarning("Seed user for role {Role} skipped: e-mail or password not configured.", roleName);
            return;
        }

        var email = settings.Email.Trim().ToLowerInvariant();
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = string.IsNullOrWhiteSpace(settings.DisplayName) ? roleName : settings.DisplayName.Trim(),
            Status = UserStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            TermsAcceptedAt = now,
            PrivacyPolicyAcceptedAt = now
        };

        var created = await userManager.CreateAsync(user, settings.Password);
        if (!created.Succeeded)
        {
            logger.LogError("Seed user {Email} could not be created: {Errors}", email, string.Join(", ", created.Errors.Select(e => e.Code)));
            return;
        }

        await userManager.AddToRoleAsync(user, roleName);
    }
}
