namespace Dockweave.API.Contracts.Requests.Auth;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    bool TermsAccepted);
