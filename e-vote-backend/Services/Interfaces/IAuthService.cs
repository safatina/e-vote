using EVote.DTOs.Auth;

namespace EVote.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto);
}
