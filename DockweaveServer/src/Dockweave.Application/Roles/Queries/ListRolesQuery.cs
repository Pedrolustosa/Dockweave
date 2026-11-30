using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Roles.Dtos;

namespace Dockweave.Application.Roles.Queries;

public sealed record ListRolesQuery : IQuery<IReadOnlyList<RoleDto>>;
