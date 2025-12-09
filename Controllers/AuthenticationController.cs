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
    public class AuthenticationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthenticationController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Register (add) a new user (registration)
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
        /// Authenticate a user by username/password
        /// </summary>
        [HttpPost("login")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(Data.Models.User), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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