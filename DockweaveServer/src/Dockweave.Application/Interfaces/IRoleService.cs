using Dockweave.Application.Roles.Dtos;

namespace Dockweave.Application.Interfaces;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> ListAsync(CancellationToken cancellationToken);
    Task<RoleDto> UpdatePermissionsAsync(string roleName, IReadOnlyCollection<string> permissions, CancellationToken cancellationToken);
}
