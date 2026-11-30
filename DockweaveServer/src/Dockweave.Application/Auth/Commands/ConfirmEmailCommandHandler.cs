using Dockweave.Application.Common;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;

namespace Dockweave.Application.Auth.Commands;

public sealed class ConfirmEmailCommandHandler(IAccountService accountService) : IRequestHandler<ConfirmEmailCommand, Unit>
{
    public async Task<Unit> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        await accountService.ConfirmEmailAsync(request.UserId, request.Token, cancellationToken);
        return Unit.Value;
    }
}
