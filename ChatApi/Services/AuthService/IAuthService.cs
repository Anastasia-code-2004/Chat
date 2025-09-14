namespace ChatApi.Services.AuthService
{
    public interface IAuthService
    {
        Task<string?> RegisterAsync(string username, string password, string? displayName = null);
        Task<string?> LoginAsync(string username, string password);
    }
}