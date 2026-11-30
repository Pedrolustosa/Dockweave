namespace Dockweave.API.Contracts.Responses.Auth;

public sealed record AuthResponse(string Token, DateTime ExpiresAtUtc, AuthUserResponse User);
