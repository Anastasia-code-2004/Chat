using ChatApi.Data;
using ChatApi.Helpers;
using ChatApi.Helpers.Results;
using ChatApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApi.Services.MessageService
{
    public class MessageService(ChatDbContext context) : IMessageService
    {
        private readonly ChatDbContext _context = context;

        public async Task<MessageResult> SendMessageAsync(Guid fromUserId, Guid toUserId, string text)
        {
            var textValidation = ValidationHelper.ValidateMessageText(text);
            if (!textValidation.IsValid)
                return MessageResult.Fail(textValidation.ErrorMessage);

            var usersExist = await _context.Users
                .Where(u => u.Id == fromUserId || u.Id == toUserId)
                .CountAsync() == 2;

            if (!usersExist)
                return MessageResult.Fail("Один или оба пользователя не найдены");

            var message = new Message
            {
                FromUserId = fromUserId,
                ToUserId = toUserId,
                Text = text,
                SentAt = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            var resultMessage = await _context.Messages
                .Include(m => m.FromUser)
                .Include(m => m.ToUser)
                .FirstAsync(m => m.Id == message.Id);

            return MessageResult.Success(resultMessage);
        }

        public async Task<IEnumerable<Message>> GetMessagesAsync(Guid user1Id, Guid user2Id, int page = 1, int pageSize = 50)
        {
            if (page < 1) page = 1;
            if (pageSize > 100) pageSize = 100;
            if (pageSize < 1) pageSize = 20;

            return await _context.Messages
                .Where(m =>
                    (m.FromUserId == user1Id && m.ToUserId == user2Id) ||
                    (m.FromUserId == user2Id && m.ToUserId == user1Id))
                .OrderByDescending(m => m.SentAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(m => m.FromUser)
                .Include(m => m.ToUser)
                .ToListAsync();
        }
    }
}