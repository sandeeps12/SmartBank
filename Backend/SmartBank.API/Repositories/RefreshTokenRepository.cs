
using Microsoft.EntityFrameworkCore;
using SmartBank.API.Data;
using SmartBank.API.Interfaces;
using SmartBank.API.Models;

namespace SmartBank.API.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _context;

    public RefreshTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken> GetByTokenHashAsync(string tokenHash)
    {
        return await _context.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash);
    }


    public async Task<List<RefreshToken>> GetActiveTokensByUserIdAsync(int userId)
    {
        return await _context.RefreshTokens
            .Where(x =>
                x.UserId == userId &&
                x.RevokedAtUtc == null &&
                x.ExpiresAtUtc > DateTime.UtcNow)
            .ToListAsync();
    }


    public async Task AddAsync(RefreshToken refreshToken)
    {
        await _context.RefreshTokens.AddAsync(refreshToken);
    }

    public void Update(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Update(refreshToken);
    }
}
