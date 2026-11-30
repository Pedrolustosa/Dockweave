namespace Dockweave.API.Contracts.Responses.Auth;

public sealed record AuthUserResponse(
    Guid Id,
    string Email,
    string DisplayName,
    DateOnly? DateOfBirth,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);
