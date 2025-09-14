using ChatApi.DTOs.Auth;
using ChatApi.Services.AuthService;
using Microsoft.AspNetCore.Mvc;

namespace ChatApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var token = await _authService.RegisterAsync(
                request.Username,
                request.Password,
                request.DisplayName
            );

            if (token == null)
                return BadRequest(new { message = "Пользователь с таким именем уже существует" });

            return Ok(new { token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var token = await _authService.LoginAsync(
                request.Username,
                request.Password
            );

            if (token == null)
                return Unauthorized(new { message = "Неверные учетные данные" });

            return Ok(new { token });
        }
    }
}