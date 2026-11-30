using Dockweave.Application.Common;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;

namespace Dockweave.Application.Auth.Commands;

public sealed class ResendConfirmationCommandHandler(IAccountService accountService) : IRequestHandler<ResendConfirmationCommand, Unit>
{
    public async Task<Unit> Handle(ResendConfirmationCommand request, CancellationToken cancellationToken)
    {
        await accountService.ResendConfirmationAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);
        return Unit.Value;
    }
}
