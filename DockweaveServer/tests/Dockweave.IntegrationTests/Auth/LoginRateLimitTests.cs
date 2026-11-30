using System.Net;
using System.Net.Http.Json;
using Dockweave.IntegrationTests.Support;

namespace Dockweave.IntegrationTests.Auth;

public class LoginRateLimitTests
{
    [Fact]
    public async Task Login_FourthAttemptForSameEmail_Returns429WithRetryAfter()
    {
        using var factory = new DockweaveFactory(new Dictionary<string, string> { ["RateLimiting:LoginPermitLimit"] = "3" });
        var client = factory.CreateClient();
        var payload = new { email = "limited@example.com", password = "Wrong#Pass1" };

        for (var i = 0; i < 3; i++)
        {
            var attempt = await client.PostAsJsonAsync("/api/auth/login", payload);
            Assert.Equal(HttpStatusCode.Unauthorized, attempt.StatusCode);
        }

        var blocked = await client.PostAsJsonAsync("/api/auth/login", payload);

        Assert.Equal(HttpStatusCode.TooManyRequests, blocked.StatusCode);
        Assert.True(blocked.Headers.Contains("Retry-After"));
        var body = await blocked.ReadJsonAsync();
        Assert.Equal("too_many_requests", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("retryAfterSeconds").GetInt32() > 0);
    }

    [Fact]
    public async Task Register_ExceedingPolicy_Returns429()
    {
        using var factory = new DockweaveFactory(new Dictionary<string, string> { ["RateLimiting:RegisterPermitLimit"] = "2" });
        var client = factory.CreateClient();

        (await client.RegisterAsync($"rl1-{Guid.NewGuid():N}@example.com")).EnsureSuccessStatusCode();
        (await client.RegisterAsync($"rl2-{Guid.NewGuid():N}@example.com")).EnsureSuccessStatusCode();
        var third = await client.RegisterAsync($"rl3-{Guid.NewGuid():N}@example.com");

        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }
}
