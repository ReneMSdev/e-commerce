using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace QuickCart.Api.Auth;

/// <summary>
/// Signs tokens with the development key, shaped like customized Clerk session
/// tokens (sub, name, email, picture, role). For local development and tests only.
/// </summary>
public class DevTokenIssuer(string signingKey)
{
    public const string Issuer = "quickcart-dev";

    public static SymmetricSecurityKey KeyFrom(string signingKey) => new(Encoding.UTF8.GetBytes(signingKey));

    public string Issue(
        string subject,
        string name,
        string? email,
        string? role = null,
        string? picture = null,
        TimeSpan? lifetime = null,
        string issuer = Issuer)
    {
        var claims = new List<Claim>
        {
            new(TokenClaims.Subject, subject),
            new(TokenClaims.Name, name),
        };
        if (email is not null) claims.Add(new Claim(TokenClaims.Email, email));
        if (role is not null) claims.Add(new Claim(TokenClaims.Role, role));
        if (picture is not null) claims.Add(new Claim(TokenClaims.Picture, picture));

        var now = DateTime.UtcNow;
        var expires = now + (lifetime ?? TimeSpan.FromHours(8));
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Subject = new ClaimsIdentity(claims),
            NotBefore = expires < now ? expires.AddMinutes(-1) : now,
            IssuedAt = expires < now ? expires.AddMinutes(-1) : now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(KeyFrom(signingKey), SecurityAlgorithms.HmacSha256),
        });
    }
}
