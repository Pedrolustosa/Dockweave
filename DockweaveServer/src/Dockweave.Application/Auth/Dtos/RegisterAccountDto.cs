namespace Dockweave.Application.Auth.Dtos;

public sealed record RegisterAccountDto(
    string Email,
    string Password,
    string DisplayName,
    DateOnly DateOfBirth,
    string? PhoneNumber);
