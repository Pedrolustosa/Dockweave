using Dockweave.API.Contracts.Responses.Roles;
using Dockweave.Application.Roles.Dtos;

namespace Dockweave.API.Mappings;

public static class RoleMappings
{
    public static RoleResponse ToResponse(this RoleDto dto)
    {
        return new RoleResponse(dto.Name, dto.IsLocked, dto.Permissions);
    }
}
