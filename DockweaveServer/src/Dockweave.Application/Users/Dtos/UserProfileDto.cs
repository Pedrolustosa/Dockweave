namespace Dockweave.Application.Users.Dtos;

public sealed record UserProfileDto(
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
    UserAddressDto? Address);
