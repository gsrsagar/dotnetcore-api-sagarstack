using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace api_web_new.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _dbContext;

        public CourseRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Course>> GetAllAsync(string? search = null, decimal? minPrice = null, decimal? maxPrice = null, bool sortByPriceDesc = false)
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .SearchByName(search)
                .FilterByPriceRange(minPrice, maxPrice)
                .OrderByPrice(sortByPriceDesc)
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _dbContext.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Course> AddAsync(Course course)
        {
            _dbContext.Courses.Add(course);
            await _dbContext.SaveChangesAsync();
            return course;
        }

        public async Task<Course?> UpdateAsync(int id, Course course)
        {
            var existing = await _dbContext.Courses.FindAsync(id);
            if (existing == null)
                return null;

            existing.CourseName = course.CourseName;
            existing.Price = course.Price;
            existing.Duration = course.Duration;

            await _dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _dbContext.Courses.FindAsync(id);
            if (existing == null)
                return false;

            _dbContext.Courses.Remove(existing);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
