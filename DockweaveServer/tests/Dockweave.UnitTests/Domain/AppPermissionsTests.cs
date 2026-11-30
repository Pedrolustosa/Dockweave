using Dockweave.Domain.Constants;

namespace Dockweave.UnitTests.Domain;

public class AppPermissionsTests
{
    [Fact]
    public void All_ContainsEveryDefaultUserPermission()
    {
        Assert.All(AppPermissions.DefaultUser, p => Assert.Contains(p, AppPermissions.All));
    }

    [Fact]
    public void DefaultUser_IncludesLocationRoute()
    {
        Assert.Contains(AppPermissions.LocationRoute, AppPermissions.DefaultUser);
    }

    [Fact]
    public void DefaultUser_DoesNotIncludeRolesOrUsersManagement()
    {
        Assert.DoesNotContain(AppPermissions.RolesUpdate, AppPermissions.DefaultUser);
        Assert.DoesNotContain(AppPermissions.UsersUpdate, AppPermissions.DefaultUser);
    }
}
