
namespace SmartBank.API.Configurations;

public class AuthCookieSettings
{
    public string RefreshTokenCookieName { get; set; } = "SmartBank.RefreshToken";

    public string SameSite { get; set; } = "Strict";
}
