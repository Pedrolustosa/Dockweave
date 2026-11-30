using Dockweave.Application.Users.Dtos;
using Dockweave.Domain.Enums;

namespace Dockweave.Application.Interfaces;

public interface IUserProfileService
{
    Task<UserProfileDto> GetAsync(Guid userId, CancellationToken cancellationToken);
    Task<UserProfileDto> UpdateAsync(Guid userId, UpdateProfileDto dto, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserListItemDto>> ListAsync(CancellationToken cancellationToken);
    Task SetStatusAsync(Guid userId, UserStatus status, CancellationToken cancellationToken);
}
