 using Microsoft.AspNetCore.Mvc;
 using Data;
 using Data.Models;
 using System.Threading.Tasks;
 using System.Linq;

namespace Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthenticationController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Registeration registeration)
        {
            registeration.Id = Guid.NewGuid();
            registeration.RegisteredAt = DateTime.UtcNow;
            registeration.IsActive = true;

            _context.Registerations.Add(registeration);
            await _context.SaveChangesAsync();

            return Ok(registeration);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginRequest)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username == loginRequest.Username && u.PasswordHash == loginRequest.PasswordHash);

            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(user);
        }
    }
}