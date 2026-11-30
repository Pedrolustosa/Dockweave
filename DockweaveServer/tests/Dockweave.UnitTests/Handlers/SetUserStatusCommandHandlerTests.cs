using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Users.Commands;
using Dockweave.Domain.Enums;
using NSubstitute;

namespace Dockweave.UnitTests.Handlers;

public class SetUserStatusCommandHandlerTests
{
    private readonly IUserProfileService _profiles = Substitute.For<IUserProfileService>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly Guid _me = Guid.NewGuid();

    public SetUserStatusCommandHandlerTests()
    {
        _currentUser.GetUserId().Returns(_me);
    }

    [Fact]
    public async Task Handle_DeactivateSelf_ThrowsCannotDeactivateSelf()
    {
        var handler = new SetUserStatusCommandHandler(_profiles, _currentUser);

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new SetUserStatusCommand(_me, UserStatus.Inactive), CancellationToken.None));

        Assert.Equal("cannot_deactivate_self", ex.Code);
        Assert.Equal(422, ex.StatusCode);
    }

    [Fact]
    public async Task Handle_DeactivateOtherUser_CallsService()
    {
        var other = Guid.NewGuid();
        var handler = new SetUserStatusCommandHandler(_profiles, _currentUser);

        await handler.Handle(new SetUserStatusCommand(other, UserStatus.Inactive), CancellationToken.None);

        await _profiles.Received(1).SetStatusAsync(other, UserStatus.Inactive, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ActivateSelf_IsAllowed()
    {
        var handler = new SetUserStatusCommandHandler(_profiles, _currentUser);

        await handler.Handle(new SetUserStatusCommand(_me, UserStatus.Active), CancellationToken.None);

        await _profiles.Received(1).SetStatusAsync(_me, UserStatus.Active, Arg.Any<CancellationToken>());
    }
}
