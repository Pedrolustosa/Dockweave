using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Users.Dtos;
using Dockweave.Domain.Entities;
using Dockweave.Domain.Enums;
using Dockweave.Infrastructure.Identity;
using Dockweave.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Dockweave.Infrastructure.Services;

public sealed class UserProfileService(
    AppDbContext db,
    UserManager<ApplicationUser> userManager,
    PermissionResolver permissionResolver,
    TimeProvider timeProvider) : IUserProfileService
{
    public async Task<UserProfileDto> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException("user_not_found");
        return await BuildProfileAsync(user, cancellationToken);
    }

    public async Task<UserProfileDto> UpdateAsync(Guid userId, UpdateProfileDto dto, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException("user_not_found");

        user.DisplayName = dto.DisplayName;
        user.DateOfBirth = dto.DateOfBirth;
        user.PhoneNumber = dto.PhoneNumber;
        user.ProfilePictureUrl = dto.ProfilePictureUrl;
        user.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        (await userManager.UpdateAsync(user)).ThrowIfFailed();

        var existing = await db.UserAddresses.FirstOrDefaultAsync(a => a.UserId == userId, cancellationToken);
        if (dto.Address is null)
        {
            if (existing is not null)
            {
                db.UserAddresses.Remove(existing);
            }
        }
        else
        {
            if (existing is null)
            {
                existing = new UserAddress { UserId = userId };
                db.UserAddresses.Add(existing);
            }

            Apply(existing, dto.Address);
        }

        await db.SaveChangesAsync(cancellationToken);

        return await BuildProfileAsync(user, cancellationToken);
    }

    public async Task<IReadOnlyList<UserListItemDto>> ListAsync(CancellationToken cancellationToken)
    {
        var users = await db.Users.AsNoTracking().OrderBy(u => u.DisplayName).ToListAsync(cancellationToken);

        var roleLinks = await (
            from userRole in db.UserRoles
            join role in db.Roles on userRole.RoleId equals role.Id
            select new { userRole.UserId, role.Name })
            .ToListAsync(cancellationToken);

        var rolesByUser = roleLinks
            .GroupBy(x => x.UserId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)g.Select(x => x.Name ?? string.Empty).OrderBy(n => n).ToList());

        return users
            .Select(u => new UserListItemDto(
                u.Id,
                u.Email ?? string.Empty,
                u.DisplayName,
                u.Status.ToString(),
                u.EmailConfirmed,
                u.CreatedAtUtc,
                rolesByUser.TryGetValue(u.Id, out var roles) ? roles : []))
            .ToList();
    }

    public async Task SetStatusAsync(Guid userId, UserStatus status, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException("user_not_found");
        user.Status = status;
        user.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        (await userManager.UpdateAsync(user)).ThrowIfFailed();
    }

    private async Task<UserProfileDto> BuildProfileAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var roles = (await userManager.GetRolesAsync(user)).OrderBy(r => r).ToList();
        var permissions = await permissionResolver.GetPermissionsAsync(roles);

        var address = await db.UserAddresses.AsNoTracking()
            .Where(a => a.UserId == user.Id)
            .Select(a => new UserAddressDto(
                a.PostalCode, a.Street, a.Number, a.Complement, a.Neighborhood, a.City, a.State, a.Country,
                a.IbgeStateCode, a.IbgeMunicipalityCode, a.Latitude, a.Longitude))
            .FirstOrDefaultAsync(cancellationToken);

        return new UserProfileDto(
            user.Id,
            user.Email ?? string.Empty,
            user.DisplayName,
            user.DateOfBirth,
            user.PhoneNumber,
            user.ProfilePictureUrl,
            user.Status.ToString(),
            user.EmailConfirmed,
            user.CreatedAtUtc,
            user.UpdatedAtUtc,
            user.TermsAcceptedAt,
            user.PrivacyPolicyAcceptedAt,
            roles,
            permissions,
            address);
    }

    private static void Apply(UserAddress entity, UserAddressDto dto)
    {
        entity.PostalCode = dto.PostalCode;
        entity.Street = dto.Street;
        entity.Number = dto.Number;
        entity.Complement = dto.Complement;
        entity.Neighborhood = dto.Neighborhood;
        entity.City = dto.City;
        entity.State = dto.State;
        entity.Country = dto.Country;
        entity.IbgeStateCode = dto.IbgeStateCode;
        entity.IbgeMunicipalityCode = dto.IbgeMunicipalityCode;
        entity.Latitude = dto.Latitude;
        entity.Longitude = dto.Longitude;
    }
}
