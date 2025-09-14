using ChatApi.Services.MessageService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace ChatApi.Hubs
{
    [Authorize]
    public class ChatHub(IMessageService messageService) : Hub
    {
        private readonly IMessageService _messageService = messageService;
        private static readonly ConcurrentDictionary<Guid, string> _userConnections = new();

        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            if (userId == null)
            {
                Context.Abort();
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, userId.Value.ToString());

            _userConnections[userId.Value] = Context.ConnectionId;

            await NotifyUsersOnlineUpdated();

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();
            if (userId != null)
            {
                _userConnections.TryRemove(userId.Value, out _);

                await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId.Value.ToString());

                await NotifyUsersOnlineUpdated();
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(Guid toUserId, string text)
        {
            var fromUserId = GetUserId();
            if (fromUserId == null)
            {
                await Clients.Caller.SendAsync("Error", "Не удалось идентифицировать пользователя");
                return;
            }

            var result = await _messageService.SendMessageAsync(fromUserId.Value, toUserId, text);

            if (!result.IsSuccess)
            {
                await Clients.Caller.SendAsync("Error", result.ErrorMessage);
                return;
            }

            var payload = new
            {
                id = result.Message!.Id,
                fromUserId = result.Message.FromUserId,
                toUserId = result.Message.ToUserId,
                text = result.Message.Text,
                sentAt = result.Message.SentAt,
                fromUser = new { result.Message.FromUser?.Username, result.Message.FromUser?.DisplayName },
                toUser = new { result.Message.ToUser?.Username, result.Message.ToUser?.DisplayName }
            };

            await Clients.Group(toUserId.ToString()).SendAsync("ReceiveMessage", payload);

            await Clients.Caller.SendAsync("MessageSent", payload);
        }

        public Task<IEnumerable<Guid>> GetOnlineUsers()
        {
            return Task.FromResult<IEnumerable<Guid>>(_userConnections.Keys.ToList());
        }

        private Guid? GetUserId()
        {
            return Guid.TryParse(Context.UserIdentifier, out var userId) ? userId : null;
        }

        private async Task NotifyUsersOnlineUpdated()
        {
            var onlineUsers = _userConnections.Keys.ToList();
            await Clients.All.SendAsync("UsersOnlineUpdated", onlineUsers);
        }
    }
}