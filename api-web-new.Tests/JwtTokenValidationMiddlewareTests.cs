using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure;
using api_web_new.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace api_web_new.Tests
{
    public class JwtTokenValidationMiddlewareTests
    {
        private static AppDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task InvokeAsync_AllowsUnauthenticatedAndNonRevokedRequests()
        {
            using var db = CreateInMemoryDbContext();
            var nextCalled = false;
            var middleware = new JwtTokenValidationMiddleware(_ => { nextCalled = true; return Task.CompletedTask; });

            var context = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Jti, "valid-jti")
                }, "TestAuth"))
            };

            await middleware.InvokeAsync(context, db);

            Assert.True(nextCalled);
        }

        [Fact]
        public async Task InvokeAsync_BlocksRevokedTokenWith401()
        {
            using var db = CreateInMemoryDbContext();
            db.RevokedTokens.Add(new RevokedToken { Jti = "revoked-jti", ExpiresAt = DateTime.UtcNow.AddMinutes(10) });
            await db.SaveChangesAsync();

            var nextCalled = false;
            var middleware = new JwtTokenValidationMiddleware(_ => { nextCalled = true; return Task.CompletedTask; });

            var context = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Jti, "revoked-jti")
                }, "TestAuth"))
            };
            context.Response.Body = new MemoryStream();

            await middleware.InvokeAsync(context, db);

            Assert.False(nextCalled);
            Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
        }

        [Fact]
        public async Task InvokeAsync_AllowsUnauthenticatedAndMissingJtiRequests()
        {
            using var db = CreateInMemoryDbContext();
            var calls = 0;
            var middleware = new JwtTokenValidationMiddleware(_ => { calls++; return Task.CompletedTask; });

            await middleware.InvokeAsync(new DefaultHttpContext(), db);
            await middleware.InvokeAsync(new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(Array.Empty<Claim>(), "TestAuth"))
            }, db);

            Assert.Equal(2, calls);
        }
    }
}
