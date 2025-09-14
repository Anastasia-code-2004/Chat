using System.ComponentModel.DataAnnotations;

namespace ChatApi.Models
{
    public class Message
    {
        public long Id { get; set; }
        public Guid FromUserId { get; set; }
        public Guid ToUserId { get; set; }

        [StringLength(2000, MinimumLength = 1)]
        public string Text { get; set; } = null!;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public User? FromUser { get; set; }
        public User? ToUser { get; set; }
    }
}
