using Dockweave.Application.Roles.Commands;
using Dockweave.Domain.Constants;

namespace Dockweave.UnitTests.Validators;

public class UpdateRolePermissionsCommandValidatorTests
{
    private readonly UpdateRolePermissionsCommandValidator _validator = new();

    [Fact]
    public void Validate_KnownPermissions_Passes()
    {
        var command = new UpdateRolePermissionsCommand("User", [AppPermissions.ProfileView]);

        Assert.True(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void Validate_UnknownPermission_Fails()
    {
        var command = new UpdateRolePermissionsCommand("User", ["Nope.Nothing"]);

        Assert.False(_validator.Validate(command).IsValid);
    }
}
