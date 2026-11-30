using Dockweave.Domain.Constants;
using Dockweave.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Dockweave.Infrastructure.Services;

public sealed class PermissionResolver(RoleManager<ApplicationRole> roleManager)
{
    public async Task<IReadOnlyList<string>> GetPermissionsAsync(IEnumerable<string> roleNames)
    {
        var permissions = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var roleName in roleNames)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role is null)
            {
                continue;
            }

            var claims = await roleManager.GetClaimsAsync(role);
            foreach (var claim in claims.Where(c => c.Type == AppPermissions.ClaimType))
            {
                permissions.Add(claim.Value);
            }
        }

        return permissions.ToList();
    }
}
