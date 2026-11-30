using Dockweave.Application.Auth.Dtos;
using Dockweave.Application.Interfaces.Messaging;

namespace Dockweave.Application.Auth.Commands;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthResultDto>;
