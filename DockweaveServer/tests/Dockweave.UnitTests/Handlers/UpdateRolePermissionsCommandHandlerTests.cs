using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Roles.Commands;
using Dockweave.Domain.Constants;
using NSubstitute;

namespace Dockweave.UnitTests.Handlers;

public class UpdateRolePermissionsCommandHandlerTests
{
    [Fact]
    public async Task Handle_AdminRole_ThrowsRoleLocked()
    {
        var roles = Substitute.For<IRoleService>();
        var handler = new UpdateRolePermissionsCommandHandler(roles);

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new UpdateRolePermissionsCommand("Admin", [AppPermissions.ProfileView]), CancellationToken.None));

        Assert.Equal("role_locked", ex.Code);
        await roles.DidNotReceiveWithAnyArgs().UpdatePermissionsAsync(default!, default!, default);
    }

    [Fact]
    public async Task Handle_UserRole_DeduplicatesPermissions()
    {
        var roles = Substitute.For<IRoleService>();
        var handler = new UpdateRolePermissionsCommandHandler(roles);

        await handler.Handle(
            new UpdateRolePermissionsCommand("User", [AppPermissions.ProfileView, AppPermissions.ProfileView]),
            CancellationToken.None);

        await roles.Received(1).UpdatePermissionsAsync(
            "User",
            Arg.Is<IReadOnlyCollection<string>>(p => p.Count == 1),
            Arg.Any<CancellationToken>());
    }
}
