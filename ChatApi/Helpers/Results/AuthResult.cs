namespace ChatApi.Helpers.Results
{
    public class AuthResult
    {
        public string? Token { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public bool IsSuccess => Token != null;

        public static AuthResult Success(string token) => new() { Token = token };
        public static AuthResult Fail(string error) => new() { ErrorMessage = error };
    }
}
