using Dockweave.Application.Auth.Dtos;
using Dockweave.Application.Settings;
using Dockweave.Infrastructure.Services;
using Dockweave.UnitTests.Support;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Dockweave.UnitTests.Services;

public class TokenServiceTests
{
    [Fact]
    public void CreateToken_IncludesSubjectRolesAndPermissions()
    {
        var settings = new JwtSettings
        {
            Issuer = "issuer",
            Audience = "audience",
            Secret = new string('s', 64),
            ExpirationMinutes = 30
        };
        var now = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var service = new TokenService(Options.Create(settings), new TestTimeProvider(now));
        var user = new AuthUserDto(Guid.NewGuid(), "a@b.com", "Alpha", null, ["Admin"], ["Users.View", "Roles.View"]);

        var result = service.CreateToken(user);

        var token = new JsonWebTokenHandler().ReadJsonWebToken(result.Token);
        Assert.Equal(user.Id.ToString(), token.Claims.First(c => c.Type == "sub").Value);
        Assert.Contains(token.Claims, c => c.Type == "role" && c.Value == "Admin");
        Assert.Equal(2, token.Claims.Count(c => c.Type == "permission"));
        Assert.Equal(now.UtcDateTime.AddMinutes(30), result.ExpiresAtUtc);
    }
}
