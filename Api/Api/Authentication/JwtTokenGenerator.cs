using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Api.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(string userId, string username, IEnumerable<string>? roles = null);
}

/// <summary>
/// Genera tokens JWT firmados con HMAC-SHA256.
/// Usa <see cref="TimeProvider"/> para ser testeable sin DateTime.UtcNow.
/// </summary>
public sealed class JwtTokenGenerator(IConfiguration config, TimeProvider timeProvider) : IJwtTokenGenerator
{
    public string GenerateToken(string userId, string username, IEnumerable<string>? roles = null)
    {
        var secret = config["Jwt:Secret"]
            ?? throw new InvalidOperationException("Jwt:Secret no está configurado.");

        if (secret.Length < 32)
            throw new InvalidOperationException("Jwt:Secret debe tener al menos 32 caracteres.");

        var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,        userId),
            new(JwtRegisteredClaimNames.UniqueName, username),
            new(JwtRegisteredClaimNames.Jti,        Guid.NewGuid().ToString()),
        };

        foreach (var role in roles ?? [])
            claims.Add(new Claim(ClaimTypes.Role, role));

        var expiry = timeProvider
            .GetUtcNow()
            .AddMinutes(config.GetValue<int>("Jwt:ExpirationMinutes", 60));

        var token = new JwtSecurityToken(
            issuer:             config["Jwt:Issuer"],
            audience:           config["Jwt:Audience"],
            claims:             claims,
            expires:            expiry.UtcDateTime,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
