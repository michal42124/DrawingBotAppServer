using Microsoft.AspNetCore.Mvc;
using server.Models;
using server.Services;
using System.Threading.Tasks;

namespace server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
            {
                return BadRequest("Full name cannot be empty.");
            }

            var user = await _userService.CreateUserAsync(fullName);
            return Ok(user);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpGet("byFullName")]
        public async Task<IActionResult> GetUserByFullName([FromQuery] string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
            {
                return BadRequest("Full name cannot be empty.");
            }

            var user = await _userService.GetUserByFullNameAsync(fullName);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // החזרת האובייקט המלא של המשתמש, כולל ה-ID
            return Ok(user);
        }
    }
}
