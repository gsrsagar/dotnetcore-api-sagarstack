using api_web_new.Application.Interfaces;
using api_web_new.Controllers;
using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace api_web_new.Tests
{
    public class CoursesControllerTests
    {
        private readonly Mock<ICourseService> _serviceMock;
        private readonly CoursesController _controller;

        public CoursesControllerTests()
        {
            _serviceMock = new Mock<ICourseService>();
            _controller = new CoursesController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithCourses()
        {
            _serviceMock.Setup(s => s.GetAllAsync(null, null, null, false))
                .ReturnsAsync(new List<CourseResponseDTO> { new() { Id = 1, CourseName = "C#" } });

            var result = await _controller.GetAll(null, null, null, false);

            var ok = Assert.IsType<OkObjectResult>(result);
            var list = Assert.IsType<List<CourseResponseDTO>>(ok.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetById_ReturnsOk_WhenFound_AndNotFound_WhenMissing()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(new CourseResponseDTO { Id = 1, CourseName = "C#" });
            _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((CourseResponseDTO?)null);

            Assert.IsType<OkObjectResult>(await _controller.GetById(1));
            Assert.IsType<NotFoundObjectResult>(await _controller.GetById(99));
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction()
        {
            var req = new CourseRequestDTO { CourseName = "ASP.NET", Price = 99m, Duration = "6W" };
            _serviceMock.Setup(s => s.CreateAsync(req)).ReturnsAsync(new CourseResponseDTO { Id = 5, CourseName = "ASP.NET" });

            var result = await _controller.Create(req);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var dto = Assert.IsType<CourseResponseDTO>(created.Value);
            Assert.Equal(5, dto.Id);
        }

        [Fact]
        public async Task Update_ReturnsOk_WhenFound_AndNotFound_WhenMissing()
        {
            var req = new CourseRequestDTO { CourseName = "Updated", Price = 50m, Duration = "4W" };
            _serviceMock.Setup(s => s.UpdateAsync(1, req)).ReturnsAsync(new CourseResponseDTO { Id = 1, CourseName = "Updated" });
            _serviceMock.Setup(s => s.UpdateAsync(99, req)).ReturnsAsync((CourseResponseDTO?)null);

            Assert.IsType<OkObjectResult>(await _controller.Update(1, req));
            Assert.IsType<NotFoundObjectResult>(await _controller.Update(99, req));
        }

        [Fact]
        public async Task Delete_ReturnsOk_WhenDeleted_AndNotFound_WhenMissing()
        {
            _serviceMock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);
            _serviceMock.Setup(s => s.DeleteAsync(99)).ReturnsAsync(false);

            Assert.IsType<OkObjectResult>(await _controller.Delete(1));
            Assert.IsType<NotFoundObjectResult>(await _controller.Delete(99));
        }
    }
}
