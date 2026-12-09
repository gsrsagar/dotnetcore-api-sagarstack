using api_web_new.Application.Interfaces;
using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.DTO.Response;
using api_web_new.csproj.Domain.Entities;
using api_web_new.Infrastructure.Repositories;

namespace api_web_new.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<List<CourseResponseDTO>> GetAllAsync(string? search = null, decimal? minPrice = null, decimal? maxPrice = null, bool sortByPriceDesc = false)
        {
            var courses = await _courseRepository.GetAllAsync(search, minPrice, maxPrice, sortByPriceDesc);
            return courses.Select(MapToResponse).ToList();
        }

        public async Task<CourseResponseDTO?> GetByIdAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            return course == null ? null : MapToResponse(course);
        }

        public async Task<CourseResponseDTO> CreateAsync(CourseRequestDTO request)
        {
            var course = new Course
            {
                CourseName = request.CourseName,
                Price = request.Price,
                Duration = request.Duration,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _courseRepository.AddAsync(course);
            return MapToResponse(created);
        }

        public async Task<CourseResponseDTO?> UpdateAsync(int id, CourseRequestDTO request)
        {
            var updated = await _courseRepository.UpdateAsync(id, new Course
            {
                CourseName = request.CourseName,
                Price = request.Price,
                Duration = request.Duration
            });

            return updated == null ? null : MapToResponse(updated);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _courseRepository.DeleteAsync(id);
        }

        private static CourseResponseDTO MapToResponse(Course course) => new()
        {
            Id = course.Id,
            CourseName = course.CourseName,
            Price = course.Price,
            Duration = course.Duration,
            CreatedAt = course.CreatedAt
        };
    }
}
