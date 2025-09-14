using ChatApi.Data;
using ChatApi.Helpers;
using ChatApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ChatApi.Services.AuthService
{
    public class AuthService(ChatDbContext context) : IAuthService
    {
        private readonly ChatDbContext _context = context;

        public async Task<string?> RegisterAsync(string username, string password, string? displayName = null)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
                return null; // уже существует

            var passwordHash = HashPassword(password);

            var user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                DisplayName = displayName
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return JwtHelper.GenerateJwtToken(user.Id, user.Username);
        }

        public async Task<string?> LoginAsync(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
                return null; // не найден

            if (!VerifyPassword(password, user.PasswordHash))
                return null; // неверный пароль

            return JwtHelper.GenerateJwtToken(user.Id, user.Username);
        }

        private static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            var hash = HashPassword(password);
            return hash == storedHash;
        }
    }
}