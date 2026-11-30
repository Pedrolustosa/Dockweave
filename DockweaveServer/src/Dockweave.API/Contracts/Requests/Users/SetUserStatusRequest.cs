using Dockweave.Domain.Enums;

namespace Dockweave.API.Contracts.Requests.Users;

public sealed record SetUserStatusRequest(UserStatus Status);
