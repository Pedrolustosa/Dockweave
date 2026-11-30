using System.Collections.Concurrent;
using Dockweave.Application.Common.Models;
using Dockweave.Application.Interfaces;

namespace Dockweave.IntegrationTests.Support;

public sealed class CapturingEmailSender : IEmailSender
{
    private readonly ConcurrentDictionary<string, EmailMessage> _last = new(StringComparer.OrdinalIgnoreCase);

    public int SentCount { get; private set; }

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        _last[message.To] = message;
        SentCount++;
        return Task.CompletedTask;
    }

    public EmailMessage? LastTo(string email)
    {
        return _last.TryGetValue(email, out var message) ? message : null;
    }
}
