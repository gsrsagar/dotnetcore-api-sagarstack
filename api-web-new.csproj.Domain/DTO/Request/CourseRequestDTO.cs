using System.ComponentModel.DataAnnotations;

namespace api_web_new.csproj.Domain.DTO.Request
{
    public class CourseRequestDTO
    {
        [Required]
        [MaxLength(150)]
        public string CourseName { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(100)]
        public string Duration { get; set; } = string.Empty;
    }
}
