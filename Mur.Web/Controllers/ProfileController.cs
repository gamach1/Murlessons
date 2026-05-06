using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Mur.Web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly string _apiBaseUrl = "https://localhost:7138";

        public ProfileController(IHttpClientFactory http) => _http = http;

        [HttpGet]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Auth");

            ViewBag.UserId = userId;
            ViewBag.UserLogin = HttpContext.Session.GetString("UserLogin");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Unauthorized();

            var client = _http.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/api/course/my/{userId}");

            if (!response.IsSuccessStatusCode)
                return BadRequest();

            var json = await response.Content.ReadAsStringAsync();
            return Content(json, "application/json");
        }

        [HttpPost]
        public async Task<IActionResult> MarkWatched([FromBody] int userCourseId)
        {
            var client = _http.CreateClient();
            var response = await client.PostAsync($"{_apiBaseUrl}/api/course/markWatched?userCourseId={userCourseId}", null);

            if (response.IsSuccessStatusCode)
                return Ok();

            return BadRequest();
        }
    }
}