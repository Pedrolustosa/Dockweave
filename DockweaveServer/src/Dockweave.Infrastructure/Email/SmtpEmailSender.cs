using System.Net;
using System.Net.Mail;
using Dockweave.Application.Common.Models;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Settings;
using Microsoft.Extensions.Options;

namespace Dockweave.Infrastructure.Email;

public sealed class SmtpEmailSender(IOptions<EmailSettings> options) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var settings = options.Value;

        using var client = new SmtpClient(settings.Host, settings.Port)
        {
            EnableSsl = settings.EnableSsl,
            Credentials = string.IsNullOrWhiteSpace(settings.User) ? null : new NetworkCredential(settings.User, settings.Password)
        };

        using var mail = new MailMessage(settings.From, message.To, message.Subject, message.HtmlBody) { IsBodyHtml = true };
        await client.SendMailAsync(mail, cancellationToken);
    }
}
