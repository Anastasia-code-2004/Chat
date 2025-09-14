using System.ComponentModel.DataAnnotations;

namespace ChatApi.DTOs.Auth
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = null!;

        [Required]
        [MinLength(6)]
        [MaxLength(100)]
        public string Password { get; set; } = null!;

        [MaxLength(100)]
        public string? DisplayName { get; set; }
    }
}