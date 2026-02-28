using Backend.DTOs;

namespace Backend.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<AuthResponseDto> RegisterClientAsync(RegisterRequestDto request);
    string GenerateJwtToken(int userId, string email, string role, int? clientId = null);
}
