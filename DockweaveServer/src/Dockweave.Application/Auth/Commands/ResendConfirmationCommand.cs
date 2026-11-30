using Dockweave.Application.Common;
using Dockweave.Application.Interfaces.Messaging;

namespace Dockweave.Application.Auth.Commands;

public sealed record ResendConfirmationCommand(string Email) : ICommand<Unit>;
