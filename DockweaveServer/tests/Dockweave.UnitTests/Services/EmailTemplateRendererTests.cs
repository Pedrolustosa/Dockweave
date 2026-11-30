using Dockweave.Infrastructure.Email;

namespace Dockweave.UnitTests.Services;

public class EmailTemplateRendererTests
{
    private readonly EmailTemplateRenderer _renderer = new();

    [Theory]
    [InlineData("account-confirmation")]
    [InlineData("resend-confirmation")]
    public void Render_KnownTemplate_ReplacesPlaceholdersAndEncodesValues(string template)
    {
        var html = _renderer.Render(template, new Dictionary<string, string>
        {
            ["DisplayName"] = "<Ana>",
            ["ConfirmationUrl"] = "http://localhost:4200/confirm-email?userId=1&token=abc",
            ["ProjectName"] = "Dockweave"
        });

        Assert.Contains("&lt;Ana&gt;", html);
        Assert.Contains("confirm-email?userId=1&amp;token=abc", html);
        Assert.DoesNotContain("{{", html);
    }

    [Fact]
    public void Render_UnknownTemplate_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => _renderer.Render("missing", new Dictionary<string, string>()));
    }
}
