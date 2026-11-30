namespace Dockweave.API.Contracts.Responses.Roles;

public sealed record RoleResponse(string Name, bool IsLocked, IReadOnlyList<string> Permissions);
