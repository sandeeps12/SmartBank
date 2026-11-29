
using SmartBank.API.Models;

namespace SmartBank.API.Interfaces;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);

    Task<List<RefreshToken>> GetActiveTokensByUserIdAsync(int userId);

    Task AddAsync(RefreshToken refreshToken);

    void Update(RefreshToken refreshToken);
}
