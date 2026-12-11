using api_web_new.Application.Services;
using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure.Repositories;
using Moq;

namespace api_web_new.Tests
{
    public class CourseServiceTests
    {
        private readonly Mock<ICourseRepository> _repoMock;
        private readonly CourseService _service;

        public CourseServiceTests()
        {
            _repoMock = new Mock<ICourseRepository>();
            _service = new CourseService(_repoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsMappedCourses()
        {
            _repoMock.Setup(r => r.GetAllAsync(null, null, null, false))
                .ReturnsAsync(new List<Course>
                {
                    new() { Id = 1, CourseName = "C# Basics", Price = 50m, Duration = "4 Weeks" }
                });

            var result = await _service.GetAllAsync();

            Assert.Single(result);
            Assert.Equal("C# Basics", result[0].CourseName);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsCourse_WhenFound_AndNull_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Course { Id = 1, CourseName = "C# Basics", Price = 50m, Duration = "4 Weeks" });
            _repoMock.Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Course?)null);

            var found = await _service.GetByIdAsync(1);
            var missing = await _service.GetByIdAsync(99);

            Assert.NotNull(found);
            Assert.Equal(1, found!.Id);
            Assert.Null(missing);
        }

        [Fact]
        public async Task CreateAsync_ReturnsCreatedCourse()
        {
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Course>()))
                .ReturnsAsync((Course c) => { c.Id = 10; return c; });

            var result = await _service.CreateAsync(new CourseRequestDTO
            {
                CourseName = "Docker Mastery",
                Price = 79.99m,
                Duration = "3 Weeks"
            });

            Assert.Equal(10, result.Id);
            Assert.Equal("Docker Mastery", result.CourseName);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsUpdated_WhenFound_AndNull_WhenNotFound()
        {
            _repoMock.Setup(r => r.UpdateAsync(1, It.IsAny<Course>()))
                .ReturnsAsync(new Course { Id = 1, CourseName = "Updated", Price = 99m, Duration = "5 Weeks" });
            _repoMock.Setup(r => r.UpdateAsync(99, It.IsAny<Course>()))
                .ReturnsAsync((Course?)null);

            var updated = await _service.UpdateAsync(1, new CourseRequestDTO { CourseName = "Updated", Price = 99m, Duration = "5 Weeks" });
            var missing = await _service.UpdateAsync(99, new CourseRequestDTO { CourseName = "X", Price = 1m, Duration = "1W" });

            Assert.NotNull(updated);
            Assert.Equal("Updated", updated!.CourseName);
            Assert.Null(missing);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsTrue_WhenDeleted_AndFalse_WhenNotFound()
        {
            _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            _repoMock.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);

            Assert.True(await _service.DeleteAsync(1));
            Assert.False(await _service.DeleteAsync(99));
        }
    }
}
