namespace ChatApi.Models
{
    public class RoomMember
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RoomId { get; set; }
        public Guid UserId { get; set; }
        public string Role { get; set; } = "member"; // "admin", "moderator", "member"
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public ChatRoom? Room { get; set; }
        public User? User { get; set; }
    }
}
