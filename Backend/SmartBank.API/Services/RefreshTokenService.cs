
using Microsoft.Extensions.Options;
using SmartBank.API.Configurations;
using SmartBank.API.DTOs;
using SmartBank.API.Exceptions;
using SmartBank.API.Interfaces;
using SmartBank.API.Models;
using System.Security.Cryptography;
using System.Text;

namespace SmartBank.API.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly RefreshTokenSettings _settings;

    public RefreshTokenService(IUnitOfWork unitOfWork, IJwtTokenService jwtTokenService, IOptions<RefreshTokenSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _settings = settings.Value;
    }

    public string GenerateRefreshToken()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes);
    }

    public string HashToken(string token)
    {
        byte[] tokenBytes = Encoding.UTF8.GetBytes(token);

        byte[] hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToHexString(hashBytes);
    }

    // Issue initial refresh token after login
    public async Task<RefreshSessionResult> CreateRefreshTokenAsync(ApplicationUser user, string ipAddress)
    {
        string rawToken = GenerateRefreshToken();

        DateTime now = DateTime.UtcNow;

        DateTime refreshExpiry =
            now.AddDays(_settings.ExpiryDays);

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(rawToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshExpiry,
            CreatedByIp = ipAddress
        };

        await _unitOfWork.RefreshTokens.AddAsync(refreshToken);

        await _unitOfWork.SaveChangesAsync();

        var accessToken = _jwtTokenService.GenerateToken(user);

        return new RefreshSessionResult
        {
            AccessToken = accessToken.Token,
            RefreshToken = rawToken,
            AccessTokenExpiresAtUtc = accessToken.ExpiresAtUtc,
            RefreshTokenExpiresAtUtc = refreshExpiry
        };
    }

    // Validate and rotate refresh token
    public async Task<RefreshSessionResult> RefreshTokenAsync(string rawToken, string ipAddress)
    {
        string tokenHash = HashToken(rawToken);

        var existingToken = await _unitOfWork.RefreshTokens.GetByTokenHashAsync(tokenHash);

        if (existingToken == null)
        {
            throw new BusinessRuleException(
                "Invalid refresh token.");
        }

        // A revoked token is being reused.
        // Revoke every active token belonging to the user.
        if (existingToken.IsRevoked)
        {
            await RevokeAllUserTokensAsync(
                existingToken.UserId,
                ipAddress);

            await _unitOfWork.SaveChangesAsync();

            throw new BusinessRuleException("Refresh token reuse detected. Please login again.");
        }

        if (existingToken.IsExpired)
        {
            throw new BusinessRuleException("Refresh token has expired. Please login again.");
        }

        var user = await _unitOfWork.Users.GetByIdAsync(existingToken.UserId);

        if (user == null || !user.IsActive)
        {
            throw new BusinessRuleException("User account is unavailable.");
        }

        // Verify linked customer is still active
        if (user.CustomerId.HasValue)
        {
            var customer = await _unitOfWork.Customers.GetActiveCustomerByIdAsync(user.CustomerId.Value);

            if (customer == null)
            {
                throw new BusinessRuleException("Customer account is inactive.");
            }
        }

        DateTime now = DateTime.UtcNow;

        // Generate replacement token
        string newRawToken = GenerateRefreshToken();

        string newTokenHash = HashToken(newRawToken);

        DateTime refreshExpiry = now.AddDays(_settings.ExpiryDays);

        var newRefreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newTokenHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshExpiry,
            CreatedByIp = ipAddress
        };

        // Revoke old token
        existingToken.RevokedAtUtc = now;

        existingToken.RevokedByIp = ipAddress;

        existingToken.ReplacedByTokenHash = newTokenHash;

        _unitOfWork.RefreshTokens.Update(existingToken);

        await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken);

        // Persist old-token revocation and new-token creation together
        await _unitOfWork.SaveChangesAsync();

        var accessToken = _jwtTokenService.GenerateToken(user);

        return new RefreshSessionResult
        {
            AccessToken = accessToken.Token,
            RefreshToken = newRawToken,
            AccessTokenExpiresAtUtc = accessToken.ExpiresAtUtc,
            RefreshTokenExpiresAtUtc = refreshExpiry
        };
    }

    // Logout: revoke one refresh token
    public async Task RevokeRefreshTokenAsync(string rawToken, string ipAddress)
    {
        string tokenHash = HashToken(rawToken);

        var refreshToken = await _unitOfWork.RefreshTokens.GetByTokenHashAsync(tokenHash);

        if (refreshToken == null || refreshToken.IsRevoked)
        {
            return;
        }

        refreshToken.RevokedAtUtc = DateTime.Now;

        refreshToken.RevokedByIp = ipAddress;

        _unitOfWork.RefreshTokens.Update(refreshToken);

        await _unitOfWork.SaveChangesAsync();
    }

    // Revoke all active tokens for a user
    private async Task RevokeAllUserTokensAsync(int userId, string ipAddress)
    {
        var tokens = await _unitOfWork.RefreshTokens.GetActiveTokensByUserIdAsync(userId);

        foreach (var token in tokens)
        {
            token.RevokedAtUtc = DateTime.Now;

            token.RevokedByIp = ipAddress;

            _unitOfWork.RefreshTokens.Update(token);
        }
    }
}
