using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Roles.Dtos;

namespace Dockweave.Application.Roles.Commands;

public sealed record UpdateRolePermissionsCommand(string RoleName, IReadOnlyList<string> Permissions) : ICommand<RoleDto>;
