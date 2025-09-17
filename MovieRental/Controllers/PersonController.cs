using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Entity;

namespace MovieRental.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly DataContext _context;
        public PersonController(DataContext context)
        {
            _context = context;
        }
        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] LoginRequest loginObj)
        {
            if (loginObj == null)
                return BadRequest();

            var user = await _context.Persons
                .FirstOrDefaultAsync(x => x.UserName == loginObj.UserName && x.PasswordHash == loginObj.PasswordHash);

            if (user == null)
                return NotFound(new { Message = "User Not Found!" });

            return Ok(new
            {
                Message = "Login Success!"
            });
        }


        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] Person userObj)
        {
            if (userObj == null)
                return BadRequest();

            await _context.Persons.AddAsync(userObj);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "User Registered!"
            });
        }







    }
}
