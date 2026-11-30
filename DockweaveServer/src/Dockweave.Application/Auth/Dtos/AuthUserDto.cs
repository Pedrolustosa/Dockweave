namespace Dockweave.Application.Auth.Dtos;

public sealed record AuthUserDto(
    Guid Id,
    string Email,
    string DisplayName,
    DateOnly? DateOfBirth,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);
