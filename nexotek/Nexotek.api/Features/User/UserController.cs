using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexotek.api.Entities.DTO.Users;
using Nexotek.api.Services.Interface.login;
using System.Security.Claims;

namespace Nexotek.api.Features.User
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController :ControllerBase 
    {
        private readonly IAuthService _authService;
        public UserController( IAuthService authService)
        {
            _authService = authService;
        }
        [Authorize]
        [HttpGet("myinfo")]
        public IActionResult GetMyInfo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = User.FindFirstValue(ClaimTypes.Email);
            var userName = User.FindFirstValue("UserName");
            var roles = User.FindAll(ClaimTypes.Role).Select(c=>c.Value);
            return Ok(new
            {
                userId,
                email,
                userName,
                roles,
                message = "This is a protected endpoint."
            });
        }
        [HttpGet("filter")]
        [Authorize]
        public async Task<IActionResult> GetUserByFilter([FromQuery] string? groupId)
        { 
            var users = await _authService.GetUsersByFilter(groupId);
            return Ok(users);
        }
        [HttpGet("groupfilter")]
        [Authorize]
        public async Task<IActionResult> GetAllGroups()
        {
            var groups = await _authService.GetAllGroups();
            return Ok(groups);
        }
            // This is a placeholder implementation. In a real application, you would call a service to get the users.

    }
}
