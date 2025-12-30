using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleAuthApi.Data;
using SimpleAuthApi.DTOs;

namespace SimpleAuthApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            Console.WriteLine("===== LOGIN HIT =====");
            Console.WriteLine($"Username: '{request.Username}'");
            Console.WriteLine($"Password: '{request.Password}'");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
            {
                Console.WriteLine("❌ USER NOT FOUND");
                return Unauthorized();
            }

            if (user.Password != request.Password)
            {
                Console.WriteLine("❌ PASSWORD SALAH");
                return Unauthorized();
            }

            Console.WriteLine("✅ LOGIN BERHASIL");

            return Ok(new { token = "dummy-token" });
        }
    }
}
