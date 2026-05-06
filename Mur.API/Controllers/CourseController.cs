using Microsoft.AspNetCore.Mvc;
using Mur.API.Data;
using Microsoft.EntityFrameworkCore;
using Mur.API.Models;

namespace Mur.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CourseController(AppDbContext db) => _db = db;

        [HttpGet("all")]
        public IActionResult GetAll() => Ok(_db.Courses.ToList());

        [HttpPost("enroll")]
        public IActionResult Enroll(int userId, int courseId)
        {
            var exists = _db.UserCourses.Any(uc => uc.UserId == userId && uc.CourseId == courseId);
            if (exists) return BadRequest("Already enrolled");
            var uc = new UserCourse { UserId = userId, CourseId = courseId, IsWatched = false };
            _db.UserCourses.Add(uc);
            _db.SaveChanges();
            return Ok();
        }

        [HttpGet("my/{userId}")]
        public IActionResult MyCourses(int userId)
        {
            var data = _db.UserCourses.Include(uc => uc.Course).Where(uc => uc.UserId == userId).ToList();
            return Ok(data);
        }

        [HttpPost("markWatched")]
        public IActionResult MarkWatched(int userCourseId)
        {
            var uc = _db.UserCourses.Find(userCourseId);
            if (uc == null) return NotFound();
            uc.IsWatched = true;
            _db.SaveChanges();
            return Ok();
        }
    }
}