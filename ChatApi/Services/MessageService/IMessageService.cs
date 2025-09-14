using ChatApi.Helpers.Results;
using ChatApi.Models;

namespace ChatApi.Services.MessageService
{
    public interface IMessageService
    {
        Task<MessageResult> SendMessageAsync(Guid fromUserId, Guid toUserId, string text);
        Task<IEnumerable<Message>> GetMessagesAsync(Guid user1Id, Guid user2Id, int page = 1, int pageSize = 50);
    }
}