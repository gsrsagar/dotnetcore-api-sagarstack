using api_web_new.Application.Interfaces;
using api_web_new.Controllers;
using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.DTO.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace api_web_new.Tests
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _controller = new AuthController(_authServiceMock.Object);
        }

        [Fact]
        public async Task Register_ReturnsOkWithAuthResponse()
        {
            var request = new RegisterRequestDTO
            {
                Username = "testuser",
                Email = "test@example.com",
                Password = "Password123!",
                Role = "User"
            }; // Arrange

            var expected = new AuthResponseDTO
            {
                AccessToken = "access-token",
                RefreshToken = "refresh-token",
                User = new UserResponseDTO { Id = 1, Username = "testuser", Email = "test@example.com", Role = "User" }
            };  // Arrnage

            _authServiceMock.Setup(s => s.RegisterAsync(request)).ReturnsAsync(expected);

            var result = await _controller.Register(request); // ACT

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthResponseDTO>(okResult.Value);
            Assert.Equal("access-token", response.AccessToken); //Asert
        }

        [Fact]
        public async Task Login_ReturnsOkWithAuthResponse()
        {
            var request = new LoginRequestDTO { UsernameOrEmail = "testuser", Password = "Password123!" };
            var expected = new AuthResponseDTO { AccessToken = "jwt-token", RefreshToken = "ref-token" };

            _authServiceMock.Setup(s => s.LoginAsync(request)).ReturnsAsync(expected);

            var result = await _controller.Login(request);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthResponseDTO>(okResult.Value);
            Assert.Equal("jwt-token", response.AccessToken);
        }

        [Fact]
        public async Task Refresh_ReturnsOkWithNewTokens()
        {
            var request = new RefreshTokenRequestDTO { RefreshToken = "old-refresh" };
            var expected = new AuthResponseDTO { AccessToken = "new-access", RefreshToken = "new-refresh" };

            _authServiceMock.Setup(s => s.RefreshTokenAsync(request)).ReturnsAsync(expected);

            var result = await _controller.Refresh(request);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthResponseDTO>(okResult.Value);
            Assert.Equal("new-access", response.AccessToken);
        }

        [Fact]
        public async Task Logout_CallsAuthServiceAndReturnsOk()
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Jti, "jti-123"),
                new Claim(JwtRegisteredClaimNames.Exp, DateTimeOffset.UtcNow.AddMinutes(30).ToUnixTimeSeconds().ToString())
            };
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")) }
            };

            var request = new RefreshTokenRequestDTO { RefreshToken = "ref-123" };
            var result = await _controller.Logout(request);

            _authServiceMock.Verify(s => s.LogoutAsync("jti-123", It.IsAny<DateTime>(), "ref-123"), Times.Once);
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task DeleteAccount_WithValidUser_ReturnsOk()
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, "1") };
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")) }
            };

            _authServiceMock.Setup(s => s.DeleteAccountAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteAccount();

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task DeleteAccount_WhenUserNotFound_ReturnsNotFound()
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, "99") };
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")) }
            };

            _authServiceMock.Setup(s => s.DeleteAccountAsync(99)).ReturnsAsync(false);

            var result = await _controller.DeleteAccount();

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("not-an-int")]
        public async Task DeleteAccount_WithInvalidUserIdClaim_ReturnsUnauthorized(string claimValue)
        {
            var claims = string.IsNullOrEmpty(claimValue)
                ? new List<Claim>()
                : new List<Claim> { new Claim(ClaimTypes.NameIdentifier, claimValue) };

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")) }
            };

            var result = await _controller.DeleteAccount();

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Logout_WithNullRequestAndMissingExp_StillCallsService()
        {
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(Array.Empty<Claim>(), "TestAuth")) }
            };

            var result = await _controller.Logout(null);

            _authServiceMock.Verify(s => s.LogoutAsync(string.Empty, It.IsAny<DateTime>(), null), Times.Once);
            Assert.IsType<OkObjectResult>(result);
        }
    }
}
