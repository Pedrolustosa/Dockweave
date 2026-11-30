using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Users.Dtos;

namespace Dockweave.Application.Users.Commands;

public sealed record UpdateMeCommand(
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    UserAddressDto? Address) : ICommand<UserProfileDto>;
