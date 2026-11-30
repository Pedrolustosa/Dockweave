namespace Dockweave.Application.Roles.Dtos;

public sealed record RoleDto(string Name, bool IsLocked, IReadOnlyList<string> Permissions);
