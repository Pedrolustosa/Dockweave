using System.Net;
using System.Net.Http.Json;
using Dockweave.IntegrationTests.Support;

namespace Dockweave.IntegrationTests.Auth;

public class LockoutTests(DockweaveFactory factory) : IClassFixture<DockweaveFactory>
{
    [Fact]
    public async Task Login_ThreeWrongPasswords_LocksAccountEvenForCorrectPassword()
    {
        var email = await factory.CreateConfirmedUserAsync();
        var client = factory.CreateClient();

        var first = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Wrong#Pass1" });
        var second = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Wrong#Pass1" });
        var third = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Wrong#Pass1" });
        var correct = await client.PostAsJsonAsync("/api/auth/login", new { email, password = TestApi.StrongPassword });

        Assert.Equal(HttpStatusCode.Unauthorized, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, third.StatusCode);
        Assert.Equal("account_locked", (await third.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, correct.StatusCode);
        Assert.Equal("account_locked", (await correct.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
