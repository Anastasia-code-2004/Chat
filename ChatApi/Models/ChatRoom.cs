namespace ChatApi.Models
{
    public class ChatRoom
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Guid CreatedById { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsPublic { get; set; } = true;

        public User? CreatedBy { get; set; }
        public ICollection<RoomMember> Members { get; set; } = new List<RoomMember>();
        public ICollection<RoomMessage> Messages { get; set; } = new List<RoomMessage>();
    }
}
