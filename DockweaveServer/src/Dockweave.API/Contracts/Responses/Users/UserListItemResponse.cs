namespace Dockweave.API.Contracts.Responses.Users;

public sealed record UserListItemResponse(
    Guid Id,
    string Email,
    string DisplayName,
    string Status,
    bool EmailConfirmed,
    DateTime CreatedAtUtc,
    IReadOnlyList<string> Roles);
