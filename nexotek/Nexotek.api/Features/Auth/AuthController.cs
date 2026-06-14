using Microsoft.AspNetCore.Mvc;
using Nexotek.api.Entities.DTO.Login;
using Nexotek.api.Services.Interface.login;

namespace Nexotek.api.Features.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;
        public AuthController(IAuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDTO registerUser)
        {
            var result = await _authService.RegisterUser(registerUser);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDTO loginUser)
        {
            var user = await _authService.LoginUser(loginUser);
            if (!user.IsSuccess)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }
            var token = await _authService.GenerateJWTToken(user.Data);
            return Ok(new
            {
                token = token.Data.Token,
                expiration = DateTime.UtcNow.AddMinutes(
                double.Parse(_configuration["JwtSettings:ExpireMinutes"]!))
            });
        }
    }
}
