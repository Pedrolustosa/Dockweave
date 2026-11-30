using Dockweave.Application.Common;
using Dockweave.Application.Interfaces.Messaging;

namespace Dockweave.Application.Auth.Commands;

public sealed record ConfirmEmailCommand(Guid UserId, string Token) : ICommand<Unit>;
