
namespace SmartBank.API.DTOs;

public class LoginSessionResult
{
    public LoginResponseDto LoginResponse { get; set; } = new();

    public string RefreshToken { get; set; } = string.Empty;

    public DateTime RefreshTokenExpiresAtUtc { get; set; }
}
