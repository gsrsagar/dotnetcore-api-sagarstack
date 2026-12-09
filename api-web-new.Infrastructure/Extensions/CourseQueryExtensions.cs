using api_web_new.csproj.Domain.Entities;

namespace api_web_new.Infrastructure.Extensions
{
    public static class CourseQueryExtensions
    {
        public static IQueryable<Course> SearchByName(this IQueryable<Course> query, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return query;

            var term = searchTerm.Trim().ToLower();
            return query.Where(c => c.CourseName.ToLower().Contains(term));
        }

        public static IQueryable<Course> FilterByPriceRange(this IQueryable<Course> query, decimal? minPrice, decimal? maxPrice)
        {
            if (minPrice.HasValue)
                query = query.Where(c => c.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(c => c.Price <= maxPrice.Value);

            return query;
        }

        public static IQueryable<Course> OrderByPrice(this IQueryable<Course> query, bool descending = false)
        {
            return descending ? query.OrderByDescending(c => c.Price) : query.OrderBy(c => c.Price);
        }
    }
}
