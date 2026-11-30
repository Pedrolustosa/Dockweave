using Dockweave.Application.Common;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Domain.Enums;

namespace Dockweave.Application.Users.Commands;

public sealed class SetUserStatusCommandHandler(IUserProfileService profileService, ICurrentUser currentUser)
    : IRequestHandler<SetUserStatusCommand, Unit>
{
    public async Task<Unit> Handle(SetUserStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.Status == UserStatus.Inactive && request.UserId == currentUser.GetUserId())
        {
            throw new DomainException("cannot_deactivate_self");
        }

        await profileService.SetStatusAsync(request.UserId, request.Status, cancellationToken);
        return Unit.Value;
    }
}
