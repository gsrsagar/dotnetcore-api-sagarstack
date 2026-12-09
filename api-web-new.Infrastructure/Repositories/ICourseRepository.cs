using api_web_new.csproj.Domain.Entities;

namespace api_web_new.Infrastructure.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync(string? search = null, decimal? minPrice = null, decimal? maxPrice = null, bool sortByPriceDesc = false);
        Task<Course?> GetByIdAsync(int id);
        Task<Course> AddAsync(Course course);
        Task<Course?> UpdateAsync(int id, Course course);
        Task<bool> DeleteAsync(int id);
    }
}
