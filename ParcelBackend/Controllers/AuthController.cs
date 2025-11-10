using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ParcelBackend.Models;
using ParcelBackend.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ParcelBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly IConfiguration _configuration;

        public AuthController(UserService userService, IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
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

            // Hash password before saving
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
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

            // ✅ Generate JWT token
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim("name", user.Name),
                new Claim("role", user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["ExpireMinutes"])),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                message = $"Welcome back, {user.Name}!",
                token = tokenString,
                role = user.Role
            });
        }
    }

    // Helper class for login request
    public class LoginRequest
    {
        public string Name { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
