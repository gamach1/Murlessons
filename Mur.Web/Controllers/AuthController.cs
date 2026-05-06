using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Mur.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly string _apiBaseUrl = "https://localhost:7138";

        public AuthController(IHttpClientFactory http) => _http = http;

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string login, string password)
        {
            var client = _http.CreateClient();
            var req = new { Login = login, Password = password };
            var content = new StringContent(JsonSerializer.Serialize(req), System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{_apiBaseUrl}/api/auth/login", content);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<LoginResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (data != null)
                {
                    HttpContext.Session.SetInt32("UserId", data.userId);
                    HttpContext.Session.SetString("UserLogin", data.login);
                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Неверный логин или пароль";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string login, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Пароли не совпадают";
                return View("Login");
            }

            var client = _http.CreateClient();
            var req = new { Login = login, Password = password };
            var content = new StringContent(JsonSerializer.Serialize(req), System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{_apiBaseUrl}/api/auth/reg", content);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<RegResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (data != null)
                {
                    HttpContext.Session.SetInt32("UserId", data.userId);
                    HttpContext.Session.SetString("UserLogin", login);
                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Пользователь с таким логином уже существует";
            return View("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }

    public class LoginResponse { public int userId { get; set; } public string login { get; set; } = ""; }
    public class RegResponse { public int userId { get; set; } }
}