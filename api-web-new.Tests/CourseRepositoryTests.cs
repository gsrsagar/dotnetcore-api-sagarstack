using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure;
using api_web_new.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace api_web_new.Tests
{
    public class CourseRepositoryTests
    {
        private static AppDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAndGetAll_WithFilters_ReturnsExpectedCourses()
        {
            using var db = CreateInMemoryDbContext();
            var repo = new CourseRepository(db);

            await repo.AddAsync(new Course { CourseName = "C# Fundamentals", Price = 49.99m, Duration = "4 Weeks" });
            await repo.AddAsync(new Course { CourseName = "ASP.NET Core API", Price = 99.99m, Duration = "6 Weeks" });

            var filtered = await repo.GetAllAsync(search: "ASP.NET", minPrice: 50m, maxPrice: 150m);

            Assert.Single(filtered);
            Assert.Equal("ASP.NET Core API", filtered[0].CourseName);
        }

        [Fact]
        public async Task UpdateAndDelete_ModifiesAndRemovesCourse()
        {
            using var db = CreateInMemoryDbContext();
            var repo = new CourseRepository(db);

            var created = await repo.AddAsync(new Course { CourseName = "Old Name", Price = 10m, Duration = "1 Week" });
            var updated = await repo.UpdateAsync(created.Id, new Course { CourseName = "New Name", Price = 20m, Duration = "2 Weeks" });

            Assert.NotNull(updated);
            Assert.Equal("New Name", updated!.CourseName);

            var deleted = await repo.DeleteAsync(created.Id);
            Assert.True(deleted);
            Assert.Null(await repo.GetByIdAsync(created.Id));

            Assert.Null(await repo.UpdateAsync(999, new Course { CourseName = "Missing", Price = 1m, Duration = "1W" }));
            Assert.False(await repo.DeleteAsync(999));
        }
    }
}
