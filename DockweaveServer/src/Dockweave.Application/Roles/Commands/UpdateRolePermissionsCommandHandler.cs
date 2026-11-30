using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Roles.Dtos;
using Dockweave.Domain.Constants;

namespace Dockweave.Application.Roles.Commands;

public sealed class UpdateRolePermissionsCommandHandler(IRoleService roleService)
    : IRequestHandler<UpdateRolePermissionsCommand, RoleDto>
{
    public async Task<RoleDto> Handle(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
    {
        if (string.Equals(request.RoleName, AppRoles.Admin, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("role_locked");
        }

        var permissions = request.Permissions.Distinct().ToList();
        return await roleService.UpdatePermissionsAsync(request.RoleName, permissions, cancellationToken);
    }
}
