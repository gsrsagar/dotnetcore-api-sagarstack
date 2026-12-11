using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure;
using api_web_new.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace api_web_new.Tests
{
    public class EmployeeRepositoryTests
    {
        private static AppDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAndGetAll_ReturnsAddedEmployees()
        {
            using var db = CreateInMemoryDbContext();
            var repo = new EmployeeRepository(db);

            await repo.Add(new Employee { FirstName = "John", LastName = "Doe" });
            await repo.Add(new Employee { FirstName = "Jane", LastName = "Smith" });

            var all = await repo.GetAll();
            Assert.Equal(2, all.Count);
        }

        [Fact]
        public async Task GetById_ReturnsEmployee_OrNullWhenMissing()
        {
            using var db = CreateInMemoryDbContext();
            var repo = new EmployeeRepository(db);

            var added = await repo.Add(new Employee { FirstName = "Alice", LastName = "Brown" });

            var found = await repo.GetById(added.Id);
            var missing = await repo.GetById(999);

            Assert.NotNull(found);
            Assert.Equal("Alice", found!.FirstName);
            Assert.Null(missing);
        }

        [Fact]
        public async Task Update_ModifiesExistingEmployee_AndReturnsNullWhenMissing()
        {
            using var db = CreateInMemoryDbContext();
            var repo = new EmployeeRepository(db);

            var added = await repo.Add(new Employee { FirstName = "Old", LastName = "Name" });

            var updated = await repo.Update(new Employee { FirstName = "New", LastName = "Name" }, added.Id);
            var missing = await repo.Update(new Employee { FirstName = "X", LastName = "Y" }, 999);

            Assert.NotNull(updated);
            Assert.Equal("New", updated!.FirstName);
            Assert.Null(missing);
        }

        [Fact]
        public async Task Delete_RemovesEmployee_AndReturnsFalseWhenMissing()
        {
            using var db = CreateInMemoryDbContext();
            var repo = new EmployeeRepository(db);

            var added = await repo.Add(new Employee { FirstName = "Temp", LastName = "User" });

            Assert.True(await repo.Delete(added.Id));
            Assert.False(await repo.Delete(999));
            Assert.Null(await repo.GetById(added.Id));
        }

        [Fact]
        public async Task GetNextId_ReturnsOneWhenEmpty_AndIncrementsAfterAdd()
        {
            using var db = CreateInMemoryDbContext();
            var repo = new EmployeeRepository(db);

            Assert.Equal(1, repo.GetNextId());

            var added = await repo.Add(new Employee { FirstName = "First", LastName = "Employee" });
            Assert.Equal(added.Id + 1, repo.GetNextId());
        }
    }
}
