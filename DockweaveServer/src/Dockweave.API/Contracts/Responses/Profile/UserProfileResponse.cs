namespace Dockweave.API.Contracts.Responses.Profile;

public sealed record UserProfileResponse(
    Guid Id,
    string Email,
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    string Status,
    bool EmailConfirmed,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    DateTime? TermsAcceptedAt,
    DateTime? PrivacyPolicyAcceptedAt,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    UserAddressResponse? Address);
