using ChatApi.Models;

namespace ChatApi.Helpers.Results
{
    public class MessageResult
    {
        public Message? Message { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public bool IsSuccess => Message != null;

        public static MessageResult Success(Message message) => new() { Message = message };
        public static MessageResult Fail(string error) => new() { ErrorMessage = error };
    }
}