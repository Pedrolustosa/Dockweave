using Dockweave.Application.Auth.Commands;

namespace Dockweave.UnitTests.Validators;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public void Validate_EmptyEmailAndPassword_Fails()
    {
        var result = _validator.Validate(new LoginCommand("", ""));

        Assert.Contains(result.Errors, e => e.PropertyName == "Email");
        Assert.Contains(result.Errors, e => e.PropertyName == "Password");
    }

    [Fact]
    public void Validate_FilledFields_Passes()
    {
        Assert.True(_validator.Validate(new LoginCommand("a@b.com", "secret")).IsValid);
    }
}
