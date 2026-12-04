using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;

namespace SalesInventory.Api.Auth;

/// <summary>JWT settings. Issuer/Audience/ExpiresMinutes are in appsettings.json; Key comes from user-secrets or env only.</summary>
public class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpiresMinutes { get; set; } = 60;

    public SymmetricSecurityKey GetSigningKey()
    {
        var bytes = Encoding.UTF8.GetBytes(Key);
        // HS256 needs at least 256 bits of key material.
        if (bytes.Length < 32)
            throw new InvalidOperationException(
                "Jwt:Key is missing or shorter than 32 bytes. Set it with: dotnet user-secrets set \"Jwt:Key\" \"<random string>\" --project src\\SalesInventory.API");
        return new SymmetricSecurityKey(bytes);
    }
}

public class JwtTokenService(JwtOptions options, TimeProvider clock) : ITokenService
{
    private readonly SigningCredentials _credentials = new(options.GetSigningKey(), SecurityAlgorithms.HmacSha256);

    public LoginResultDto CreateToken(string userId, string email, IEnumerable<string> roles)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(options.ExpiresMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        // One "role" claim per role; JwtBearer maps it to ClaimTypes.Role so [Authorize(Roles=...)] works.
        claims.AddRange(roles.Select(r => new Claim("role", r)));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = options.Issuer,
            Audience = options.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = now,
            IssuedAt = now,
            Expires = expires,
            SigningCredentials = _credentials
        });
        return new LoginResultDto(token, expires);
    }
}
