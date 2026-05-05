using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KMC_EventAPI.Data;
using KMC_EventAPI.Models;

namespace KMC_EventAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- 1. Register API ---
        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
            {
                return BadRequest(new { message = "Email already registered!" });
            }

            // සැබෑ ලෝකයේදී මෙතනදී Password එක Hash කරන්න ඕනේ.
            // දැනට අපි සරලව සේව් කරමු.
            _context.Users.Add(user);
            await _context.Set<User>().AddAsync(user); // DbContext එකේ User DbSet එක හරහා
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registration successful!" });
        }

        // AuthController.cs ඇතුළේ දාන්න
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        // --- 2. Login API ---
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginData)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginData.Email && u.PasswordHash == loginData.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password!" });
            }

            // සාර්ථක නම් User ගේ විස්තර සහ Token එකක් වගේ දෙයක් යවන්න පුළුවන්
            return Ok(new
            {
                message = "Login successful!",
                token = "dummy-jwt-token", // පස්සේ කාලෙක මෙතනට නියම JWT එකක් දාන්න පුළුවන්
                email = user.Email,
                role = user.Role
            });
        }
    }

    // Login Request එක ගන්න පොඩි Class එකක්
    public class UserLoginDto
    {
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
    }
}