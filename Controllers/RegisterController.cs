
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using Data;
using Data.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RegisterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegisterController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Register a new attendee
        /// </summary>
        [HttpPost("register")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(Data.Models.Registeration), StatusCodes.Status200OK)]
        public async Task<IActionResult> Register([FromBody] Registeration registeration)
        {
            registeration.Id = Guid.NewGuid();
            registeration.RegisteredAt = DateTime.UtcNow;
            registeration.IsActive = true;

            _context.Registerations.Add(registeration);
            await _context.SaveChangesAsync();

            return Ok(registeration);
        }
        /// <summary>
        /// Check the registration status by email
        /// </summary>
        [HttpPost("CheckStatus")]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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