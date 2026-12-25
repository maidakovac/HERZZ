using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Herzz.Services.Auth;

public sealed class TokenService(IOptions<JwtOptions> options)
{
    public (string Token, DateTime ExpiresAtUtc) Create(int userId, IEnumerable<string> roles)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(options.Value.ExpiresMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.Key));
        var claims = new List<Claim>
        {
            new(TokenClaims.UserId, userId.ToString()),
            new(TokenClaims.TokenId, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(TokenClaims.Role, role)));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = options.Value.Issuer,
            Audience = options.Value.Audience,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });

        return (token, expiresAt);
    }
}
