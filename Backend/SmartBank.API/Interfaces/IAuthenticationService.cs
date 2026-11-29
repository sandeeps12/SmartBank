
using SmartBank.API.DTOs;

namespace SmartBank.API.Interfaces;

public interface IAuthenticationService
{
    Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<LoginSessionResult> LoginAsync(LoginRequestDto dto, string ipAddress);
}
