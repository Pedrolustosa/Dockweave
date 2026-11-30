using Dockweave.Application.Common.Models;
using Dockweave.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Dockweave.Infrastructure.Email;

public sealed class LogEmailSender(ILogger<LogEmailSender> logger) : IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation("E-mail to {To} | {Subject} | Link: {Link}", message.To, message.Subject, message.ActionUrl ?? "-");
        return Task.CompletedTask;
    }
}
