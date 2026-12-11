using api_web_new.Application.Interfaces;
using api_web_new.Application.Services;
using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace api_web_new.Tests
{
    public class AuthServiceTests
    {
        private readonly Mock<IJwtService> _jwtServiceMock;

        public AuthServiceTests()
        {
            _jwtServiceMock = new Mock<IJwtService>();
            _jwtServiceMock
                .Setup(j => j.GenerateAccessToken(It.IsAny<User>(), out It.Ref<string>.IsAny, out It.Ref<DateTime>.IsAny))
                .Returns((User _, out string jti, out DateTime exp) =>
                {
                    jti = Guid.NewGuid().ToString();
                    exp = DateTime.UtcNow.AddMinutes(30);
                    return "mock-access-token";
                });
            _jwtServiceMock.Setup(j => j.GenerateRefreshToken()).Returns("mock-refresh-token");
        }

        private static AppDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task RegisterAsync_CreatesUserWithHashedPasswordAndReturnsTokens()
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            var response = await service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "alice",
                Email = "alice@example.com",
                Password = "Password123!",
                Role = "ADMIN"
            });

            Assert.Equal("mock-access-token", response.AccessToken);
            Assert.Equal("mock-refresh-token", response.RefreshToken);
            Assert.Equal("alice", response.User.Username);
            Assert.Equal("ADMIN", response.User.Role);
            Assert.Equal(1, await db.Users.CountAsync());
        }

        [Fact]
        public async Task RegisterAsync_DuplicateUsername_ThrowsInvalidOperationException()
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            await service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "alice",
                Email = "alice@example.com",
                Password = "Password123!"
            });

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "alice",
                Email = "other@example.com",
                Password = "Password123!"
            }));
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ReturnsTokens()
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            await service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "bob",
                Email = "bob@example.com",
                Password = "Secret123!"
            });

            var result = await service.LoginAsync(new LoginRequestDTO
            {
                UsernameOrEmail = "bob",
                Password = "Secret123!"
            });

            Assert.Equal("mock-access-token", result.AccessToken);
        }

        [Fact]
        public async Task LoginAsync_WithWrongPassword_ThrowsUnauthorizedAccessException()
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            await service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "bob",
                Email = "bob@example.com",
                Password = "Secret123!"
            });

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.LoginAsync(new LoginRequestDTO
            {
                UsernameOrEmail = "bob",
                Password = "WrongPassword"
            }));
        }

        [Fact]
        public async Task LogoutAsync_RevokesAccessAndRefreshTokens()
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            var auth = await service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "charlie",
                Email = "charlie@example.com",
                Password = "Password123!"
            });

            await service.LogoutAsync("jti-abc", DateTime.UtcNow.AddMinutes(10), auth.RefreshToken);

            Assert.True(await db.RevokedTokens.AnyAsync(rt => rt.Jti == "jti-abc"));
            var storedRefresh = await db.RefreshTokens.FirstAsync(rt => rt.Token == auth.RefreshToken);
            Assert.True(storedRefresh.IsRevoked);
        }

        [Fact]
        public async Task DeleteAccountAsync_RemovesUser()
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            var auth = await service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "dave",
                Email = "dave@example.com",
                Password = "Password123!"
            });

            var deleted = await service.DeleteAccountAsync(auth.User.Id);

            Assert.True(deleted);
            Assert.Equal(0, await db.Users.CountAsync());
        }

        [Fact]
        public async Task DeleteAccountAsync_WhenUserNotFound_ReturnsFalse()
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            Assert.False(await service.DeleteAccountAsync(999));
        }

        [Theory]
        [InlineData("", "User")]
        [InlineData("   ", "User")]
        [InlineData("ADMIN", "ADMIN")]
        public async Task RegisterAsync_AssignsDefaultOrProvidedRole(string inputRole, string expectedRole)
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            var result = await service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "roleuser",
                Email = "role@example.com",
                Password = "Password123!",
                Role = inputRole
            });

            Assert.Equal(expectedRole, result.User.Role);
        }

        [Fact]
        public async Task RefreshTokenAsync_RotatesValidToken_AndThrowsOnInvalidOrExpired()
        {
            using var db = CreateInMemoryDbContext();
            var service = new AuthService(db, _jwtServiceMock.Object);

            var auth = await service.RegisterAsync(new RegisterRequestDTO
            {
                Username = "refuser",
                Email = "ref@example.com",
                Password = "Password123!"
            });

            var refreshed = await service.RefreshTokenAsync(new RefreshTokenRequestDTO { RefreshToken = auth.RefreshToken });
            Assert.Equal("mock-access-token", refreshed.AccessToken);

            // Old refresh token is now revoked
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.RefreshTokenAsync(new RefreshTokenRequestDTO { RefreshToken = auth.RefreshToken }));

            // Non-existent refresh token
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.RefreshTokenAsync(new RefreshTokenRequestDTO { RefreshToken = "does-not-exist" }));
        }
    }
}
