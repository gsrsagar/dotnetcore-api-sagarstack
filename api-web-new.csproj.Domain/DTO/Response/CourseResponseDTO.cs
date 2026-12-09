namespace api_web_new.csproj.Domain.DTO.Response
{
    public class CourseResponseDTO
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Duration { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
