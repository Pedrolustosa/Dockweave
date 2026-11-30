namespace Dockweave.API.Contracts.Requests.Roles;

public sealed record UpdateRolePermissionsRequest(IReadOnlyList<string> Permissions);
