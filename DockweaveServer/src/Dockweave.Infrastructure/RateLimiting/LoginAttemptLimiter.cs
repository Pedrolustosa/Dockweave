using System.Collections.Concurrent;
using Dockweave.Application.Auth.Dtos;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Settings;
using Microsoft.Extensions.Options;

namespace Dockweave.Infrastructure.RateLimiting;

public sealed class LoginAttemptLimiter(IOptions<RateLimitingSettings> options, TimeProvider timeProvider) : ILoginAttemptLimiter
{
    private readonly ConcurrentDictionary<string, Queue<DateTimeOffset>> _hits = new();

    public LoginAttemptResultDto Acquire(string ipAddress, string email)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow();
        var window = TimeSpan.FromMinutes(settings.LoginWindowMinutes);

        var pair = TryHit(PairKey(ipAddress, email), settings.LoginPermitLimit, window, now);
        if (!pair.IsAllowed)
        {
            return pair;
        }

        return TryHit($"ip:{ipAddress}", settings.LoginIpPermitLimit, window, now);
    }

    public void Reset(string ipAddress, string email)
    {
        _hits.TryRemove(PairKey(ipAddress, email), out _);
    }

    private static string PairKey(string ipAddress, string email)
    {
        return $"pair:{ipAddress}|{email.Trim().ToLowerInvariant()}";
    }

    private LoginAttemptResultDto TryHit(string key, int limit, TimeSpan window, DateTimeOffset now)
    {
        var queue = _hits.GetOrAdd(key, _ => new Queue<DateTimeOffset>());

        lock (queue)
        {
            while (queue.Count > 0 && now - queue.Peek() >= window)
            {
                queue.Dequeue();
            }

            if (queue.Count >= limit)
            {
                var retryAfter = (int)Math.Ceiling((queue.Peek() + window - now).TotalSeconds);
                return new LoginAttemptResultDto(false, Math.Max(retryAfter, 1));
            }

            queue.Enqueue(now);
            return new LoginAttemptResultDto(true, 0);
        }
    }
}
