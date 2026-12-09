using api_web_new.Application.Interfaces;
using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.DTO.Response;
using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace api_web_new.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _dbContext;
        private readonly IJwtService _jwtService;

        public AuthService(AppDbContext dbContext, IJwtService jwtService)
        {
            _dbContext = dbContext;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterRequestDTO request)
        {
            var exists = await _dbContext.Users
                .AnyAsync(u => u.Username == request.Username || u.Email == request.Email);

            if (exists)
                throw new InvalidOperationException("Username or Email already exists.");

            CreatePasswordHash(request.Password, out var passwordHash, out var passwordSalt);

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return await IssueTokensAsync(user);
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request)
        {
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail);

            if (user == null || !VerifyPasswordHash(request.Password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedAccessException("Invalid username/email or password.");

            return await IssueTokensAsync(user);
        }

        public async Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenRequestDTO request)
        {
            var storedToken = await _dbContext.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

            if (storedToken == null || storedToken.IsRevoked || storedToken.ExpiresAt <= DateTime.UtcNow || storedToken.User == null)
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            storedToken.IsRevoked = true;
            await _dbContext.SaveChangesAsync();

            return await IssueTokensAsync(storedToken.User);
        }

        public async Task LogoutAsync(string jti, DateTime expiresAt, string? refreshToken)
        {
            if (!string.IsNullOrWhiteSpace(jti))
            {
                var alreadyRevoked = await _dbContext.RevokedTokens.AnyAsync(rt => rt.Jti == jti);
                if (!alreadyRevoked)
                {
                    _dbContext.RevokedTokens.Add(new RevokedToken
                    {
                        Jti = jti,
                        ExpiresAt = expiresAt,
                        RevokedAt = DateTime.UtcNow
                    });
                }
            }

            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                var storedRefresh = await _dbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);
                if (storedRefresh != null)
                {
                    storedRefresh.IsRevoked = true;
                }
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> DeleteAccountAsync(int userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                return false;

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        private async Task<AuthResponseDTO> IssueTokensAsync(User user)
        {
            var accessToken = _jwtService.GenerateAccessToken(user, out _, out var accessExpiresAt);
            var refreshTokenValue = _jwtService.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenValue,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false
            };

            _dbContext.RefreshTokens.Add(refreshToken);
            await _dbContext.SaveChangesAsync();

            return new AuthResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
                AccessTokenExpiresAt = accessExpiresAt,
                User = new UserResponseDTO
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                }
            };
        }

        private static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new HMACSHA512();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        private static bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var hmac = new HMACSHA512(storedSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }
    }
}
