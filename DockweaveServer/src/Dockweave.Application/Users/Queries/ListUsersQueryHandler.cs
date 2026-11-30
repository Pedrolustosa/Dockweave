using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Users.Dtos;

namespace Dockweave.Application.Users.Queries;

public sealed class ListUsersQueryHandler(IUserProfileService profileService)
    : IRequestHandler<ListUsersQuery, IReadOnlyList<UserListItemDto>>
{
    public async Task<IReadOnlyList<UserListItemDto>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
    {
        return await profileService.ListAsync(cancellationToken);
    }
}
