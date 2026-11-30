using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Users.Dtos;

namespace Dockweave.Application.Users.Queries;

public sealed class GetMeQueryHandler(IUserProfileService profileService, ICurrentUser currentUser)
    : IRequestHandler<GetMeQuery, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        return await profileService.GetAsync(currentUser.GetUserId(), cancellationToken);
    }
}
