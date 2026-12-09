using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.DTO.Response;

namespace api_web_new.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterRequestDTO request);
        Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request);
        Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenRequestDTO request);
        Task LogoutAsync(string jti, DateTime expiresAt, string? refreshToken);
        Task<bool> DeleteAccountAsync(int userId);
    }
}
