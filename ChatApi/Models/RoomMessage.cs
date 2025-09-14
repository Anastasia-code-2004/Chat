namespace ChatApi.Models
{
    public class RoomMessage
    {
        public long Id { get; set; }
        public Guid RoomId { get; set; }
        public Guid UserId { get; set; }
        public string Text { get; set; } = null!;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsEdited { get; set; }
        public DateTime? EditedAt { get; set; }

        public ChatRoom? Room { get; set; }
        public User? User { get; set; }
    }
}
