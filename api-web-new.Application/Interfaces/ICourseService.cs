using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.DTO.Response;

namespace api_web_new.Application.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseResponseDTO>> GetAllAsync(string? search = null, decimal? minPrice = null, decimal? maxPrice = null, bool sortByPriceDesc = false);
        Task<CourseResponseDTO?> GetByIdAsync(int id);
        Task<CourseResponseDTO> CreateAsync(CourseRequestDTO request);
        Task<CourseResponseDTO?> UpdateAsync(int id, CourseRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}
