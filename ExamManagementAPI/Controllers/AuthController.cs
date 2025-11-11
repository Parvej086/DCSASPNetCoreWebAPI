using ExamManagementAPI.UserService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static ExamManagementAPI.DTOs.UserDTOs;

namespace ExamManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        public AuthController(IUserService userService) => _userService = userService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
            var user = await _userService.RegisterAsync(dto.Name, dto.Email, dto.Password, "User");
            return Ok(new { user.Id, user.Name, user.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var user = await _userService.LoginAsync(dto.Email, dto.Password);

            if (user == null) return Unauthorized("Invalid credentials");

            // Include role in JWT claims
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Role, user.Role),
        new Claim(ClaimTypes.Email, user.Email)
    };
            // Session set karna
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Role", user.Role);

            return Ok(new { user.Id, user.Name, user.Email, user.Role });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            // dto should have: Email, OldPassword, NewPassword
            var success = await _userService.ResetPasswordAsync(dto.Email, dto.OldPassword, dto.NewPassword);

            if (!success)
                return BadRequest("Invalid email or old password");

            return Ok("Password reset successfully");
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(); // Clears the user identity and claims
            return Ok("Logged out successfully");
        }
    }
}
