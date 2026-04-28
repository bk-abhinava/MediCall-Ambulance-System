using AmbulanceAPI.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using AmbulanceAPI.Models;   // make sure namespace matches your project
using AmbulanceAPI;          // for ApplicationDbContext

namespace AmbulanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        // ✅ Constructor (IMPORTANT FIX)
        public AuthController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ REGISTER API
        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            if (_db.Users.Any(x => x.Username == user.Username))
                return BadRequest("User already exists");

            _db.Users.Add(user);
            _db.SaveChanges();

            return Ok("User Registered");
        }

        // ✅ LOGIN API
        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            var u = _db.Users.FirstOrDefault(x =>
                x.Username == user.Username &&
                x.Password == user.Password
            );

            if (u == null)
                return Unauthorized("Invalid credentials");

            return Ok(new
            {
                message = "Login Success",
                username = u.Username
            });
        }
    }
}