using System.ComponentModel.DataAnnotations;

namespace ChatApi.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = null!;

        [StringLength(255)]
        public string PasswordHash { get; set; } = null!;

        [StringLength(100)]
        public string? DisplayName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}