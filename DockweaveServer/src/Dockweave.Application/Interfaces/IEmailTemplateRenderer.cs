namespace Dockweave.Application.Interfaces;

public interface IEmailTemplateRenderer
{
    string Render(string templateName, IReadOnlyDictionary<string, string> values);
}
