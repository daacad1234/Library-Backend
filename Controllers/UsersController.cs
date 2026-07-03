using Microsoft.AspNetCore.Mvc;
using LibraryAPI.Data;
using LibraryAPI.Models;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public UsersController(LibraryDbContext context)
        {
            _context = context;
        }

        // POST: api/users/login -> Check username and password (LINQ: FirstOrDefault)
        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginRequest)
        {
            User? user = _context.Users.FirstOrDefault(u =>
                u.Username == loginRequest.Username && u.Password == loginRequest.Password);

            if (user == null)
                return Unauthorized("Invalid username or password.");

            return Ok(new { Message = "Login successful", Username = user.Username });
        }
    }
}
