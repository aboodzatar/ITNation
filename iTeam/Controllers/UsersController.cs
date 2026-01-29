using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using iTeam.DTOs;
using iTeam.Models;

namespace iTeam.Controllers
{
    [Authorize(Roles = "Admin")]

    public class UsersController : Controller
    {
        private readonly HttpClient _httpClient;

        public UsersController()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://itnation-api-836130517543.us-central1.run.app/api/")
            };
        }

        // GET: /Users
        public async Task<IActionResult> Index()
        {
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("Account/all-users");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load users.";
                return View(new List<UserWithRolesDto>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<UserWithRolesDto>>(json);

            return View(users);
        }

        // POST: /Users/PromoteToAdmin
        [HttpPost]
        public async Task<IActionResult> PromoteToAdmin(string username)
        {
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(JsonConvert.SerializeObject(new { Username = username }), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Account/promote-to-admin", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = $"User '{username}' role updated.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = $"Failed to update role: {error}";
            }

            return RedirectToAction("Index");
        }

        // POST: /Users/ChangePassword
        [HttpPost]
        public async Task<IActionResult> ChangePassword(AdminChangePasswordModel model)
        {
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Account/admin-change-password", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = $"Password changed for '{model.Username}'.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = $"Failed to change password: {error}";
            }

            return RedirectToAction("Index");
        }
    }
}