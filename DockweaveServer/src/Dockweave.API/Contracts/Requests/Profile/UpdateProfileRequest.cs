namespace Dockweave.API.Contracts.Requests.Profile;

public sealed record UpdateProfileRequest(
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    UserAddressRequest? Address);
