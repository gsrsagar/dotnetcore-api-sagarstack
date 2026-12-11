using api_web_new.Application.Interfaces;
using api_web_new.Application.Services;
using api_web_new.Infrastructure;
using api_web_new.Infrastructure.Repositories;
using api_web_new.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace api_web_new.Tests
{
    public class ProgramTests
    {
        [Fact]
        public void ServiceRegistration_ResolvesAuthAndCourseServices()
        {
            var services = new ServiceCollection();
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JwtSettings:SecretKey"] = "SuperSecretKeyForJwtAuthenticationMinimum32CharactersLong!",
                    ["JwtSettings:Issuer"] = "api-web-new",
                    ["JwtSettings:Audience"] = "api-web-new-clients"
                })
                .Build();

            services.AddSingleton<IConfiguration>(config);
            services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("ProgramDiTest"));
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ICourseService, CourseService>();

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            Assert.NotNull(scope.ServiceProvider.GetService<IJwtService>());
            Assert.NotNull(scope.ServiceProvider.GetService<IAuthService>());
            Assert.NotNull(scope.ServiceProvider.GetService<ICourseRepository>());
            Assert.NotNull(scope.ServiceProvider.GetService<ICourseService>());
        }
    }
}
