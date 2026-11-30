using Dockweave.Application.Settings;
using Dockweave.Infrastructure.RateLimiting;
using Dockweave.UnitTests.Support;
using Microsoft.Extensions.Options;

namespace Dockweave.UnitTests.Services;

public class LoginAttemptLimiterTests
{
    private readonly TestTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));

    private LoginAttemptLimiter Create(int permitLimit = 3, int ipLimit = 20)
    {
        var settings = new RateLimitingSettings { LoginPermitLimit = permitLimit, LoginWindowMinutes = 5, LoginIpPermitLimit = ipLimit };
        return new LoginAttemptLimiter(Options.Create(settings), _time);
    }

    [Fact]
    public void Acquire_ExceedingPermitLimit_BlocksWithRetryAfter()
    {
        var limiter = Create();

        for (var i = 0; i < 3; i++)
        {
            Assert.True(limiter.Acquire("1.1.1.1", "a@b.com").IsAllowed);
        }

        var blocked = limiter.Acquire("1.1.1.1", "a@b.com");

        Assert.False(blocked.IsAllowed);
        Assert.InRange(blocked.RetryAfterSeconds, 1, 300);
    }

    [Fact]
    public void Acquire_DifferentEmail_IsTrackedSeparately()
    {
        var limiter = Create();
        for (var i = 0; i < 3; i++)
        {
            limiter.Acquire("1.1.1.1", "a@b.com");
        }

        Assert.True(limiter.Acquire("1.1.1.1", "other@b.com").IsAllowed);
    }

    [Fact]
    public void Reset_ClearsPairCounter()
    {
        var limiter = Create();
        for (var i = 0; i < 3; i++)
        {
            limiter.Acquire("1.1.1.1", "a@b.com");
        }

        limiter.Reset("1.1.1.1", "a@b.com");

        Assert.True(limiter.Acquire("1.1.1.1", "a@b.com").IsAllowed);
    }

    [Fact]
    public void Acquire_AfterWindow_AllowsAgain()
    {
        var limiter = Create();
        for (var i = 0; i < 3; i++)
        {
            limiter.Acquire("1.1.1.1", "a@b.com");
        }

        _time.Now = _time.Now.AddMinutes(6);

        Assert.True(limiter.Acquire("1.1.1.1", "a@b.com").IsAllowed);
    }

    [Fact]
    public void Acquire_ExceedingIpLimit_BlocksAcrossEmails()
    {
        var limiter = Create(permitLimit: 10, ipLimit: 2);

        Assert.True(limiter.Acquire("2.2.2.2", "a@b.com").IsAllowed);
        Assert.True(limiter.Acquire("2.2.2.2", "b@b.com").IsAllowed);
        Assert.False(limiter.Acquire("2.2.2.2", "c@b.com").IsAllowed);
    }
}
