
using SmartBank.API.DTOs;
using SmartBank.API.Models;

namespace SmartBank.API.Interfaces;

public interface IRefreshTokenService
{
    string GenerateRefreshToken();

    string HashToken(string token);

    Task<RefreshSessionResult> CreateRefreshTokenAsync(ApplicationUser user, string ipAddress);

    Task<RefreshSessionResult> RefreshTokenAsync(string rawToken, string ipAddress);

    Task RevokeRefreshTokenAsync(string rawToken, string ipAddress);
}
