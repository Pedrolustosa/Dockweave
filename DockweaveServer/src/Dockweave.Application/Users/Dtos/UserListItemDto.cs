namespace Dockweave.Application.Users.Dtos;

public sealed record UserListItemDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Status,
    bool EmailConfirmed,
    DateTime CreatedAtUtc,
    IReadOnlyList<string> Roles);
