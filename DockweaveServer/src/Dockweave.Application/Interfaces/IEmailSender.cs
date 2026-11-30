using Dockweave.Application.Common.Models;

namespace Dockweave.Application.Interfaces;

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
