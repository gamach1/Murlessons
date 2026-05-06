using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Mur.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly string _apiBaseUrl = "https://localhost:7138";

        public HomeController(IHttpClientFactory http) => _http = http;

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Auth");

            var client = _http.CreateClient();
            var courses = await client.GetFromJsonAsync<List<CourseDto>>($"{_apiBaseUrl}/api/course/all");
            return View(courses);
        }

        [HttpPost]
        public async Task<IActionResult> Enroll([FromBody] EnrollReq req)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Unauthorized();

            var client = _http.CreateClient();
            await client.PostAsync($"{_apiBaseUrl}/api/course/enroll?userId={userId}&courseId={req.courseId}", null);
            return Ok();
        }
    }

    public class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Descr { get; set; } = "";
        public string LessonUrl { get; set; } = "";
    }

    public class EnrollReq
    {
        public int courseId { get; set; }
    }
}