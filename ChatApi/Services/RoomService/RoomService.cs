using ChatApi.Data;
using ChatApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApi.Services.RoomService
{
    public class RoomService(ChatDbContext context) : IRoomService
    {
        private readonly ChatDbContext _context = context;

        public async Task<ChatRoom> CreateRoomAsync(Guid creatorId, string name, string? description, bool isPublic)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Room name is required");

            if (name.Length > 100)
                throw new ArgumentException("Room name too long");

            // Проверяем существование пользователя
            var userExists = await _context.Users.AnyAsync(u => u.Id == creatorId);
            if (!userExists)
                throw new ArgumentException("User not found");

            var room = new ChatRoom
            {
                Name = name,
                Description = description,
                CreatedById = creatorId,
                IsPublic = isPublic,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatRooms.Add(room);

            // Добавляем создателя как админа
            var member = new RoomMember
            {
                RoomId = room.Id,
                UserId = creatorId,
                Role = "admin",
                JoinedAt = DateTime.UtcNow
            };
            _context.RoomMembers.Add(member);

            await _context.SaveChangesAsync();

            await _context.Entry(room)
                .Reference(r => r.CreatedBy)
                .LoadAsync();

            return room;
        }

        public async Task<bool> JoinRoomAsync(Guid userId, Guid roomId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            var roomExists = await _context.ChatRooms.AnyAsync(r => r.Id == roomId);

            if (!userExists || !roomExists)
                return false;

            var alreadyMember = await _context.RoomMembers
                .AnyAsync(rm => rm.RoomId == roomId && rm.UserId == userId);

            if (alreadyMember)
                return false;

            var member = new RoomMember
            {
                RoomId = roomId,
                UserId = userId,
                Role = "member",
                JoinedAt = DateTime.UtcNow
            };

            _context.RoomMembers.Add(member);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> LeaveRoomAsync(Guid userId, Guid roomId)
        {
            var member = await _context.RoomMembers
                .FirstOrDefaultAsync(rm => rm.RoomId == roomId && rm.UserId == userId);

            if (member == null)
                return false;

            _context.RoomMembers.Remove(member);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<RoomMessage> SendRoomMessageAsync(Guid userId, Guid roomId, string text)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Message text is required");

            if (text.Length > 2000)
                throw new ArgumentException("Message too long");

            // Проверяем что пользователь состоит в комнате
            var isMember = await _context.RoomMembers
                .AnyAsync(rm => rm.RoomId == roomId && rm.UserId == userId);

            if (!isMember)
                throw new InvalidOperationException("User is not a member of this room");

            var message = new RoomMessage
            {
                RoomId = roomId,
                UserId = userId,
                Text = text,
                SentAt = DateTime.UtcNow
            };

            _context.RoomMessages.Add(message);
            await _context.SaveChangesAsync();

            // Загружаем связанные данные
            await _context.Entry(message)
                .Reference(m => m.User)
                .LoadAsync();

            await _context.Entry(message)
                .Reference(m => m.Room)
                .LoadAsync();

            return message;
        }

        public async Task<IEnumerable<ChatRoom>> GetUserRoomsAsync(Guid userId)
        {
            return await _context.RoomMembers
                .Where(rm => rm.UserId == userId)
                .Include(rm => rm.Room)
                .ThenInclude(r => r.CreatedBy)
                .Select(rm => rm.Room)
                .ToListAsync();
        }

        public async Task<IEnumerable<RoomMessage>> GetRoomMessagesAsync(Guid roomId, int page = 1, int pageSize = 50)
        {
            // Валидация пагинации
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            return await _context.RoomMessages
                .Where(rm => rm.RoomId == roomId)
                .OrderByDescending(rm => rm.SentAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(rm => rm.User)
                .Include(rm => rm.Room)
                .ToListAsync();
        }

        // Дополнительные полезные методы
        public async Task<bool> IsUserInRoomAsync(Guid userId, Guid roomId)
        {
            return await _context.RoomMembers
                .AnyAsync(rm => rm.RoomId == roomId && rm.UserId == userId);
        }

        public async Task<ChatRoom?> GetRoomByIdAsync(Guid roomId)
        {
            return await _context.ChatRooms
                .Include(r => r.CreatedBy)
                .FirstOrDefaultAsync(r => r.Id == roomId);
        }
    }
}