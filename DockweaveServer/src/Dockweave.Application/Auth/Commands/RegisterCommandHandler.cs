using Dockweave.Application.Auth.Dtos;
using Dockweave.Application.Common;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;

namespace Dockweave.Application.Auth.Commands;

public sealed class RegisterCommandHandler(IAccountService accountService) : IRequestHandler<RegisterCommand, Unit>
{
    public async Task<Unit> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var phone = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();

        await accountService.RegisterAsync(
            new RegisterAccountDto(
                request.Email.Trim().ToLowerInvariant(),
                request.Password,
                request.DisplayName.Trim(),
                request.DateOfBirth!.Value,
                phone),
            cancellationToken);

        return Unit.Value;
    }
}
