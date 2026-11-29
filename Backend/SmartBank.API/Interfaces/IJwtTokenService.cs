
using SmartBank.API.Models;

namespace SmartBank.API.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(ApplicationUser user);
}
