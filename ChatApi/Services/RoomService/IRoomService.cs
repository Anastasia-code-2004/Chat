using ChatApi.Models;

namespace ChatApi.Services.RoomService
{
    public interface IRoomService
    {
        Task<ChatRoom> CreateRoomAsync(Guid creatorId, string name, string? description, bool isPublic);
        Task<bool> JoinRoomAsync(Guid userId, Guid roomId);
        Task<bool> LeaveRoomAsync(Guid userId, Guid roomId);
        Task<RoomMessage> SendRoomMessageAsync(Guid userId, Guid roomId, string text);
        Task<IEnumerable<ChatRoom>> GetUserRoomsAsync(Guid userId);
        Task<IEnumerable<RoomMessage>> GetRoomMessagesAsync(Guid roomId, int page = 1, int pageSize = 50);
    }
}
