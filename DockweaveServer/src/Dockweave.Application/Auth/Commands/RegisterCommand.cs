using Dockweave.Application.Common;
using Dockweave.Application.Interfaces.Messaging;

namespace Dockweave.Application.Auth.Commands;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    bool TermsAccepted) : ICommand<Unit>;
