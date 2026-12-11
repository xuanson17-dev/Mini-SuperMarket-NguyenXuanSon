using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            string? role = request.Username switch
            {
                "admin" when request.Password == "123456" => "Admin",
                "cashier" when request.Password == "123456" => "Cashier",
                _ => null
            };

            if (role is null)
            {
                return Unauthorized(new { success = false, message = "Sai tài kho?n ho?c m?t kh?u!" });
            }

            return Ok(new
            {
                success = true,
                token = GenerateJwtToken(request.Username, role),
                role
            });
        }

        private string GenerateJwtToken(string username, string role)
        {
            var secret = _configuration["JwtSettings:Secret"]
                ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
