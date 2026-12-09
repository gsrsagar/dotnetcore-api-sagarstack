using api_web_new.csproj.Domain.Entities;
using System.Security.Claims;

namespace api_web_new.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user, out string jti, out DateTime expiresAt);
        string GenerateRefreshToken();
        ClaimsPrincipal? ValidateToken(string token);
    }
}
