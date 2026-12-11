using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure.Extensions;

namespace api_web_new.Tests
{
    public class CourseQueryExtensionsTests
    {
        private static IQueryable<Course> GetSampleCourses() => new List<Course>
        {
            new() { Id = 1, CourseName = "C# Fundamentals", Price = 49.99m, Duration = "4 Weeks" },
            new() { Id = 2, CourseName = "ASP.NET Core API", Price = 99.99m, Duration = "6 Weeks" },
            new() { Id = 3, CourseName = "Docker & Kubernetes", Price = 149.99m, Duration = "8 Weeks" }
        }.AsQueryable();

        [Fact]
        public void SearchByName_MatchesCaseInsensitively_AndReturnsAllWhenNullOrEmpty()
        {
            var courses = GetSampleCourses();

            Assert.Single(courses.SearchByName("asp.net").ToList());
            Assert.Empty(courses.SearchByName("Python").ToList());
            Assert.Equal(3, courses.SearchByName(null).Count());
            Assert.Equal(3, courses.SearchByName("   ").Count());
        }

        [Fact]
        public void FilterByPriceRange_FiltersMinMax_AndReturnsEmptyWhenOutOfRange()
        {
            var courses = GetSampleCourses();

            Assert.Equal(2, courses.FilterByPriceRange(50m, null).Count());
            Assert.Equal(2, courses.FilterByPriceRange(null, 100m).Count());
            Assert.Single(courses.FilterByPriceRange(60m, 120m).ToList());
            Assert.Empty(courses.FilterByPriceRange(500m, 1000m).ToList());
        }

        [Fact]
        public void OrderByPrice_SortsAscendingAndDescending()
        {
            var courses = GetSampleCourses();

            var asc = courses.OrderByPrice(descending: false).ToList();
            var desc = courses.OrderByPrice(descending: true).ToList();

            Assert.Equal(49.99m, asc.First().Price);
            Assert.Equal(149.99m, desc.First().Price);
        }
    }
}
