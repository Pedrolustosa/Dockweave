using System.Net;
using System.Net.Http.Json;
using Dockweave.IntegrationTests.Support;

namespace Dockweave.IntegrationTests.Auth;

public class AuthFlowTests(DockweaveFactory factory) : IClassFixture<DockweaveFactory>
{
    [Fact]
    public async Task Register_ValidRequest_Returns201WithoutToken()
    {
        var client = factory.CreateClient();

        var response = await client.RegisterAsync($"new-{Guid.NewGuid():N}@example.com");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.False(body.TryGetProperty("token", out _));
        Assert.True(body.GetProperty("emailConfirmationRequired").GetBoolean());
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409()
    {
        var client = factory.CreateClient();
        var email = $"dup-{Guid.NewGuid():N}@example.com";
        (await client.RegisterAsync(email)).EnsureSuccessStatusCode();

        var second = await client.RegisterAsync(email);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal("email_already_registered", (await second.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Register_WeakPassword_Returns400WithFieldErrors()
    {
        var client = factory.CreateClient();

        var response = await client.RegisterAsync($"weak-{Guid.NewGuid():N}@example.com", "weak");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.Equal("validation_failed", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("errors").TryGetProperty("password", out _));
    }

    [Fact]
    public async Task Login_BeforeEmailConfirmation_Returns403EmailNotConfirmed()
    {
        var client = factory.CreateClient();
        var email = $"unconfirmed-{Guid.NewGuid():N}@example.com";
        (await client.RegisterAsync(email)).EnsureSuccessStatusCode();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = TestApi.StrongPassword });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("email_not_confirmed", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task ConfirmThenLogin_Succeeds_WithUserRole()
    {
        var email = await factory.CreateConfirmedUserAsync();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = TestApi.StrongPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = (await response.ReadJsonAsync()).GetProperty("user");
        Assert.Equal("1990-05-20", user.GetProperty("dateOfBirth").GetString());
        Assert.Contains(user.GetProperty("roles").EnumerateArray(), r => r.GetString() == "User");
        Assert.Contains(user.GetProperty("permissions").EnumerateArray(), p => p.GetString() == "Location.Route");
    }

    [Fact]
    public async Task Login_UnknownUserAndWrongPassword_ReturnSameInvalidCredentials()
    {
        var client = factory.CreateClient();

        var unknown = await client.PostAsJsonAsync("/api/auth/login", new { email = "ghost@example.com", password = "Whatever#1" });
        var wrong = await client.PostAsJsonAsync("/api/auth/login", new { email = DockweaveFactory.AdminEmail, password = "Wrong#Pass1" });

        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal("invalid_credentials", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("invalid_credentials", (await wrong.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Login_SeededAdmin_HasAdminRoleAndAllPermissions()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = DockweaveFactory.AdminEmail, password = DockweaveFactory.AdminPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = (await response.ReadJsonAsync()).GetProperty("user");
        Assert.Contains(user.GetProperty("roles").EnumerateArray(), r => r.GetString() == "Admin");
        Assert.Contains(user.GetProperty("permissions").EnumerateArray(), p => p.GetString() == "Roles.Update");
    }

    [Fact]
    public async Task ResendConfirmation_UnknownEmail_StillReturns202()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/resend-confirmation", new { email = "nobody@example.com" });

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }

    [Fact]
    public async Task ResendConfirmation_RightAfterRegistration_RespectsMinimumInterval()
    {
        var client = factory.CreateClient();
        var email = $"resend-{Guid.NewGuid():N}@example.com";
        (await client.RegisterAsync(email)).EnsureSuccessStatusCode();
        var before = factory.Emails.SentCount;

        var response = await client.PostAsJsonAsync("/api/auth/resend-confirmation", new { email });

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Equal(before, factory.Emails.SentCount);
    }

    [Fact]
    public async Task ConfirmEmail_InvalidToken_Returns400()
    {
        var client = factory.CreateClient();
        var email = $"badtoken-{Guid.NewGuid():N}@example.com";
        (await client.RegisterAsync(email)).EnsureSuccessStatusCode();
        var userId = new Uri(factory.Emails.LastTo(email)!.ActionUrl!).Query.Split('&')[0].Split('=')[1];

        var response = await client.PostAsJsonAsync("/api/auth/confirm-email", new { userId, token = "bm90LWEtdG9rZW4" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_confirmation_token", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
