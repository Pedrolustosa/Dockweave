namespace Dockweave.API.Contracts.Responses.Auth;

public sealed record RegisterResponse(string Email, bool EmailConfirmationRequired);
