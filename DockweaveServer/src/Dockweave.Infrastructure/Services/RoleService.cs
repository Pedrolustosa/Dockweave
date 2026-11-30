using System.Security.Claims;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Roles.Dtos;
using Dockweave.Domain.Constants;
using Dockweave.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Dockweave.Infrastructure.Services;

public sealed class RoleService(RoleManager<ApplicationRole> roleManager) : IRoleService
{
    public async Task<IReadOnlyList<RoleDto>> ListAsync(CancellationToken cancellationToken)
    {
        var roles = await roleManager.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync(cancellationToken);
        var result = new List<RoleDto>();

        foreach (var role in roles)
        {
            result.Add(await ToDtoAsync(role));
        }

        return result;
    }

    public async Task<RoleDto> UpdatePermissionsAsync(string roleName, IReadOnlyCollection<string> permissions, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByNameAsync(roleName) ?? throw new NotFoundException("role_not_found");

        if (role.Name == AppRoles.Admin)
        {
            throw new DomainException("role_locked");
        }

        var current = (await roleManager.GetClaimsAsync(role)).Where(c => c.Type == AppPermissions.ClaimType).ToList();

        foreach (var claim in current.Where(c => !permissions.Contains(c.Value)))
        {
            (await roleManager.RemoveClaimAsync(role, claim)).ThrowIfFailed();
        }

        foreach (var permission in permissions.Where(p => current.All(c => c.Value != p)))
        {
            (await roleManager.AddClaimAsync(role, new Claim(AppPermissions.ClaimType, permission))).ThrowIfFailed();
        }

        return await ToDtoAsync(role);
    }

    private async Task<RoleDto> ToDtoAsync(ApplicationRole role)
    {
        var claims = await roleManager.GetClaimsAsync(role);
        var permissions = claims
            .Where(c => c.Type == AppPermissions.ClaimType)
            .Select(c => c.Value)
            .OrderBy(v => v, StringComparer.Ordinal)
            .ToList();

        return new RoleDto(role.Name ?? string.Empty, role.Name == AppRoles.Admin, permissions);
    }
}
