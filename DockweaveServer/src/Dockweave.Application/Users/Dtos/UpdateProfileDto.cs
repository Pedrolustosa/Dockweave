namespace Dockweave.Application.Users.Dtos;

public sealed record UpdateProfileDto(
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    UserAddressDto? Address);
