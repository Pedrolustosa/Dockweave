using Dockweave.Application.Common;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Domain.Enums;

namespace Dockweave.Application.Users.Commands;

public sealed record SetUserStatusCommand(Guid UserId, UserStatus Status) : ICommand<Unit>;
