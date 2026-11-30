using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Users.Dtos;

namespace Dockweave.Application.Users.Queries;

public sealed record GetMeQuery : IQuery<UserProfileDto>;
