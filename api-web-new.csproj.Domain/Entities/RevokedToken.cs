using System.ComponentModel.DataAnnotations;

namespace api_web_new.csproj.Domain.Entities
{
    public class RevokedToken
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(128)]
        public string Jti { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public DateTime RevokedAt { get; set; } = DateTime.UtcNow;
    }
}
