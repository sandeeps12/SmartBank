
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using SmartBank.API.Configurations;
using SmartBank.API.Interfaces;
using SmartBank.API.Models;

namespace SmartBank.API.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _jwtSettings;

    public JwtTokenService(IOptions<JwtSettings> jwtOptions)
    {
        _jwtSettings = jwtOptions.Value;
    }

    public (string Token, DateTime ExpiresAtUtc) GenerateToken(ApplicationUser user)
    {
        // 1. Get current UTC time
        DateTime issuedAt = DateTime.Now;

        // 2. Calculate token expiry
        DateTime expiresAt = issuedAt.AddMinutes(_jwtSettings.AccessTokenMinutes);

        // 3. Create user claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),

            new Claim(ClaimTypes.Name,user.UserName),

            new Claim( ClaimTypes.Email, user.Email),

            new Claim(ClaimTypes.Role,user.Role),

            new Claim("customerId", user.CustomerId?.ToString() ?? string.Empty),

            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // 4. Convert secret key into bytes
        var keyBytes = Encoding.UTF8.GetBytes(_jwtSettings.Key);

        // 5. Create security key
        var securityKey = new SymmetricSecurityKey(keyBytes);

        // 6. Define signing credentials
        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        // 7. Create JWT
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: issuedAt,
            expires: expiresAt,
            signingCredentials: credentials
        );

        // 8. Convert token object into string
        string tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return (tokenString, expiresAt);
    }
}
