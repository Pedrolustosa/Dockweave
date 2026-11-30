using System.Security.Claims;
using System.Text;
using Dockweave.Application.Auth.Dtos;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Settings;
using Dockweave.Domain.Constants;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Dockweave.Infrastructure.Services;

public sealed class TokenService(IOptions<JwtSettings> options, TimeProvider timeProvider) : ITokenService
{
    public TokenResultDto CreateToken(AuthUserDto user)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(settings.ExpirationMinutes);

        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("email", user.Email),
            new("name", user.DisplayName),
            new("jti", Guid.NewGuid().ToString())
        };
        claims.AddRange(user.Roles.Select(r => new Claim("role", r)));
        claims.AddRange(user.Permissions.Select(p => new Claim(AppPermissions.ClaimType, p)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            NotBefore = now,
            IssuedAt = now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new TokenResultDto(token, expires);
    }
}
