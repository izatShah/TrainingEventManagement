
using Microsoft.AspNetCore.Mvc;
using Data;
using Data.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegisterController(AppDbContext context)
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
        [HttpPost("CheckStatus")]
        public IActionResult CheckStatus([FromBody] string Email) {
            var registration = _context.Registerations
                .FirstOrDefault(r => r.Email == Email);

            if (registration == null)
            {
                return NotFound("No registration found for the provided email.");
            }

            return Ok(new { registration.IsActive, registration.RegisteredAt });
        }
    }
}