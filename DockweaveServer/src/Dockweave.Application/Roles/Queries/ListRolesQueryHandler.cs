using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Roles.Dtos;

namespace Dockweave.Application.Roles.Queries;

public sealed class ListRolesQueryHandler(IRoleService roleService)
    : IRequestHandler<ListRolesQuery, IReadOnlyList<RoleDto>>
{
    public async Task<IReadOnlyList<RoleDto>> Handle(ListRolesQuery request, CancellationToken cancellationToken)
    {
        return await roleService.ListAsync(cancellationToken);
    }
}
