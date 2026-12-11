using api_web_new.csproj.Domain.Entities;
using api_web_new.Services;
using Microsoft.Extensions.Configuration;

namespace api_web_new.Tests
{
    public class JwtServiceTests
    {
        private readonly JwtService _jwtService;

        public JwtServiceTests()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JwtSettings:SecretKey"] = "SuperSecretKeyForJwtAuthenticationMinimum32CharactersLong!",
                    ["JwtSettings:Issuer"] = "api-web-new",
                    ["JwtSettings:Audience"] = "api-web-new-clients",
                    ["JwtSettings:AccessTokenExpirationMinutes"] = "30"
                })
                .Build();

            _jwtService = new JwtService(config);
        }

        [Fact]
        public void GenerateAccessToken_And_ValidateToken_Succeeds()
        {
            var user = new User { Id = 1, Username = "admin", Email = "admin@test.com", Role = "ADMIN" };

            var token = _jwtService.GenerateAccessToken(user, out var jti, out var expiresAt);
            var principal = _jwtService.ValidateToken(token);

            Assert.False(string.IsNullOrWhiteSpace(token));
            Assert.False(string.IsNullOrWhiteSpace(jti));
            Assert.True(expiresAt > DateTime.UtcNow);
            Assert.NotNull(principal);
            Assert.True(principal!.IsInRole("ADMIN"));
        }

        [Fact]
        public void ValidateToken_WithInvalidToken_ReturnsNull()
        {
            var principal = _jwtService.ValidateToken("invalid.jwt.token");
            Assert.Null(principal);
        }

        [Fact]
        public void GenerateRefreshToken_ReturnsUniqueNonEmptyStrings()
        {
            var t1 = _jwtService.GenerateRefreshToken();
            var t2 = _jwtService.GenerateRefreshToken();

            Assert.False(string.IsNullOrWhiteSpace(t1));
            Assert.NotEqual(t1, t2);
        }
    }
}
