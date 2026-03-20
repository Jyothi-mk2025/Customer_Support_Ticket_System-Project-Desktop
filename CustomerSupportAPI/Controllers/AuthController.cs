using CustomerSupportAPI.Data;
using CustomerSupportAPI.Models;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerSupportAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DapperContext _context;

        public AuthController(DapperContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginUser)
        {
            using var connection = _context.CreateConnection();

            var query = "SELECT * FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash";

            var user = await connection.QueryFirstOrDefaultAsync<User>(query, new
            {
                Username = loginUser.Username,
                PasswordHash = loginUser.PasswordHash
            });

            if (user == null)
                return Unauthorized("Invalid username or password");

            return Ok(new
            {
                user.UserId,
                user.Username,
                user.Role
            });
        }

        [HttpGet("admins")]
        public async Task<IActionResult> GetAdmins()
        {
            try
            {
                using var connection = _context.CreateConnection();

                var admins = await connection.QueryAsync<User>(
                    "SELECT UserId, Username FROM Users WHERE Role = 'Admin'");

                return Ok(new { success = true, data = admins });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
