using System.Net;
using System.Net.Http.Json;
using Dockweave.IntegrationTests.Support;

namespace Dockweave.IntegrationTests.Admin;

public class UsersAndRolesTests(DockweaveFactory factory) : IClassFixture<DockweaveFactory>
{
    private Task<HttpClient> AdminClientAsync()
    {
        return factory.CreateAuthenticatedClientAsync(DockweaveFactory.AdminEmail, DockweaveFactory.AdminPassword);
    }

    private static async Task<string> FindUserIdAsync(HttpClient admin, string email)
    {
        var users = await (await admin.GetAsync("/api/users")).ReadJsonAsync();
        return users.EnumerateArray().First(u => u.GetProperty("email").GetString() == email).GetProperty("id").GetString()!;
    }

    [Fact]
    public async Task ListUsers_AsAdmin_ReturnsSeededUsersWithRoles()
    {
        var admin = await AdminClientAsync();

        var response = await admin.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var users = await response.ReadJsonAsync();
        Assert.Contains(users.EnumerateArray(), u => u.GetProperty("email").GetString() == DockweaveFactory.SeedUserEmail);
    }

    [Fact]
    public async Task DeactivateUser_BlocksNewLoginsAndInvalidatesExistingSession()
    {
        var admin = await AdminClientAsync();
        var email = await factory.CreateConfirmedUserAsync();
        var userClient = await factory.CreateAuthenticatedClientAsync(email, TestApi.StrongPassword);
        var userId = await FindUserIdAsync(admin, email);

        var deactivate = await admin.PutAsJsonAsync($"/api/users/{userId}/status", new { status = "Inactive" });

        Assert.Equal(HttpStatusCode.NoContent, deactivate.StatusCode);

        var orphan = await userClient.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, orphan.StatusCode);

        var login = await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email, password = TestApi.StrongPassword });
        Assert.Equal(HttpStatusCode.Forbidden, login.StatusCode);
        Assert.Equal("user_inactive", (await login.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task DeactivateSelf_Returns422CannotDeactivateSelf()
    {
        var admin = await AdminClientAsync();
        var adminId = await FindUserIdAsync(admin, DockweaveFactory.AdminEmail);

        var response = await admin.PutAsJsonAsync($"/api/users/{adminId}/status", new { status = "Inactive" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("cannot_deactivate_self", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task ListRoles_ReturnsAdminLockedAndUserUnlocked()
    {
        var admin = await AdminClientAsync();

        var roles = await (await admin.GetAsync("/api/roles")).ReadJsonAsync();

        var adminRole = roles.EnumerateArray().First(r => r.GetProperty("name").GetString() == "Admin");
        var userRole = roles.EnumerateArray().First(r => r.GetProperty("name").GetString() == "User");
        Assert.True(adminRole.GetProperty("isLocked").GetBoolean());
        Assert.False(userRole.GetProperty("isLocked").GetBoolean());
    }

    [Fact]
    public async Task UpdateAdminPermissions_Returns422RoleLocked()
    {
        var admin = await AdminClientAsync();

        var response = await admin.PutAsJsonAsync("/api/roles/Admin/permissions", new { permissions = new[] { "Profile.View" } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("role_locked", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task UpdateUserRolePermissions_ReplacesPermissionSet()
    {
        var admin = await AdminClientAsync();
        var all = new[] { "Profile.View", "Profile.Update", "Location.View", "Location.Search", "Location.Route" };

        var reduced = await admin.PutAsJsonAsync("/api/roles/User/permissions", new { permissions = new[] { "Profile.View", "Profile.Update", "Location.View" } });
        Assert.Equal(HttpStatusCode.OK, reduced.StatusCode);
        var permissions = (await reduced.ReadJsonAsync()).GetProperty("permissions").EnumerateArray().Select(p => p.GetString()).ToList();
        Assert.DoesNotContain("Location.Route", permissions);

        var restored = await admin.PutAsJsonAsync("/api/roles/User/permissions", new { permissions = all });
        Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
        Assert.Contains("Location.Route", (await restored.ReadJsonAsync()).GetProperty("permissions").EnumerateArray().Select(p => p.GetString()));
    }

    [Fact]
    public async Task UpdateRolePermissions_UnknownPermission_Returns400()
    {
        var admin = await AdminClientAsync();

        var response = await admin.PutAsJsonAsync("/api/roles/User/permissions", new { permissions = new[] { "Nope.Nothing" } });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
