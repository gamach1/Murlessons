using Microsoft.AspNetCore.Mvc;
using Mur.API.Data;
using Mur.API.Models;

namespace Mur.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AuthController(AppDbContext db) => _db = db;

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginReq req)
        {
            var user = _db.Users.FirstOrDefault(u => u.Login == req.Login && u.PwdHash == req.Password);
            if (user == null) return Unauthorized();
            return Ok(new { userId = user.Id, login = user.Login });
        }

        [HttpPost("reg")]
        public IActionResult Register([FromBody] LoginReq req)
        {
            if (_db.Users.Any(u => u.Login == req.Login)) return BadRequest("Login exists");
            var user = new User { Login = req.Login, PwdHash = req.Password, AvatarPath = "" };
            _db.Users.Add(user);
            _db.SaveChanges();
            return Ok(new { userId = user.Id });
        }
    }

    public class LoginReq { public string Login { get; set; } = ""; public string Password { get; set; } = ""; }
}