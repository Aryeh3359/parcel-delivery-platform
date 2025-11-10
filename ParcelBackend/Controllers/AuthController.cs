using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ParcelBackend.Models;
using ParcelBackend.Services;

namespace ParcelBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthController(UserService userService)
        {
            _userService = userService;
        }

        // POST: api/auth/signup
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] User user)
        {
            if (string.IsNullOrEmpty(user.Name) || string.IsNullOrEmpty(user.Password) || string.IsNullOrEmpty(user.Role))
                return BadRequest(new { message = "Missing fields" });

            var existing = await _userService.GetUserByNameAsync(user.Name);
            if (existing != null)
                return BadRequest(new { message = "User already exists" });

            await _userService.CreateUserAsync(user);
            return Ok(new { message = "Signup successful!" });
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            var user = await _userService.GetUserByNameAsync(login.Name);
            if (user == null)
                return BadRequest(new { message = "User not found" });

            bool valid = BCrypt.Net.BCrypt.Verify(login.Password, user.Password);
            if (!valid)
                return BadRequest(new { message = "Invalid password" });

            return Ok(new { message = $"Welcome back, {user.Name}!", role = user.Role });
        }
    }

    // Helper class for login request
    public class LoginRequest
    {
        public string Name { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
