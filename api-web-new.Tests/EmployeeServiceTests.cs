using api_web_new.Application.Services;
using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.Infrastructure;
using api_web_new.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace api_web_new.Tests
{
    public class EmployeeServiceTests
    {
        private static AppDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAndGetAll_CreatesAndReturnsEmployees()
        {
            using var db = CreateInMemoryDbContext();
            var service = new EmployeeService(new EmployeeRepository(db));

            var added = await service.Add(new EmployeeRequestDTO { FirstName = "John", LastName = "Doe", Email = "john@example.com" });
            var all = await service.GetAll();

            Assert.Equal("John", added.FirstName);
            Assert.Single(all);
        }

        [Fact]
        public async Task GetById_ReturnsEmployee_WhenFound_AndNull_WhenMissing()
        {
            using var db = CreateInMemoryDbContext();
            var service = new EmployeeService(new EmployeeRepository(db));

            var added = await service.Add(new EmployeeRequestDTO { FirstName = "Alice", LastName = "Smith", Email = "alice@example.com" });

            Assert.NotNull(await service.GetById(added.Id));
            Assert.Null(await service.GetById(999));
        }

        [Fact]
        public async Task Update_UpdatesExisting_AndReturnsNull_WhenMissing()
        {
            using var db = CreateInMemoryDbContext();
            var service = new EmployeeService(new EmployeeRepository(db));

            var added = await service.Add(new EmployeeRequestDTO { FirstName = "Old", LastName = "Name", Email = "old@example.com" });

            var updated = await service.Update(new EmployeeRequestDTO { FirstName = "New", LastName = "Name", Email = "new@example.com" }, added.Id);
            var missing = await service.Update(new EmployeeRequestDTO { FirstName = "X", LastName = "Y", Email = "x@example.com" }, 999);

            Assert.NotNull(updated);
            Assert.Equal("New", updated.FirstName);
            Assert.Null(missing);
        }

        [Fact]
        public async Task Delete_ReturnsTrue_WhenDeleted_AndFalse_WhenMissing()
        {
            using var db = CreateInMemoryDbContext();
            var service = new EmployeeService(new EmployeeRepository(db));

            var added = await service.Add(new EmployeeRequestDTO { FirstName = "Temp", LastName = "User", Email = "temp@example.com" });

            Assert.True(await service.Delete(added.Id));
            Assert.False(await service.Delete(999));
        }
    }
}
