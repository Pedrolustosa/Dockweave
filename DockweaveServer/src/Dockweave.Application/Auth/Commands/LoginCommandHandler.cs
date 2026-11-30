using Dockweave.Application.Auth.Dtos;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;

namespace Dockweave.Application.Auth.Commands;

public sealed class LoginCommandHandler(IAccountService accountService) : IRequestHandler<LoginCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return await accountService.LoginAsync(request.Email.Trim().ToLowerInvariant(), request.Password, cancellationToken);
    }
}
