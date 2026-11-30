using System.Net;
using Dockweave.Application.Interfaces;

namespace Dockweave.Infrastructure.Email;

public sealed class EmailTemplateRenderer : IEmailTemplateRenderer
{
    public string Render(string templateName, IReadOnlyDictionary<string, string> values)
    {
        var assembly = typeof(EmailTemplateRenderer).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith($".{templateName}.html", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"E-mail template '{templateName}' not found.");

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);
        var html = reader.ReadToEnd();

        foreach (var (key, value) in values)
        {
            html = html.Replace("{{" + key + "}}", WebUtility.HtmlEncode(value));
        }

        return html;
    }
}
