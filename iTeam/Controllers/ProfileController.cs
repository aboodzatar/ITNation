using iTeam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace iTeam.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProfileController()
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

        public async Task<IActionResult> Index()
        {
            try
            {
                var token = Request.Cookies["JWTToken"];
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Get Profile Data
                var profileResponse = await _httpClient.GetAsync("Account/profile");
                if (!profileResponse.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Failed to load profile.";
                    return View(new ProfileViewModel());
                }

                var profileJson = await profileResponse.Content.ReadAsStringAsync();
                var profile = JsonConvert.DeserializeObject<ProfileViewModel>(profileJson);

                // GET MY REQUESTS
                var requestsResponse = await _httpClient.GetAsync("ITFactoryRequests/my-requests");
                if (requestsResponse.IsSuccessStatusCode)
                {
                    var requestsJson = await requestsResponse.Content.ReadAsStringAsync();
                    var myRequests = JsonConvert.DeserializeObject<List<ITFactoryRequest>>(requestsJson);
                    profile.MyRequests = myRequests;
                }
                else
                {
                    TempData["WarningMessage"] = "Could not load your requests.";
                }

                return View(profile);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return View(new ProfileViewModel());
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(UpdateUserModel model)
        {
            try
            {
                var token = Request.Cookies["JWTToken"];
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("Account/update-info", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Profile updated successfully.";
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Failed to update: {error}";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            {
                TempData["PasswordError"] = "New password and confirmation do not match.";
                return RedirectToAction("Index");
            }

            var token = Request.Cookies["JWTToken"];
            if (string.IsNullOrEmpty(token))
            {
                TempData["ErrorMessage"] = "You are not logged in.";
                return RedirectToAction("Index");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var apiModel = new
            {
                CurrentPassword = model.OldPassword,
                NewPassword = model.NewPassword
            };

            var content = new StringContent(JsonConvert.SerializeObject(apiModel), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Account/change-password", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Password changed successfully.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();

                // Check for "PasswordMismatch" in the error response
                if (error.Contains("PasswordMismatch"))
                {
                    TempData["PasswordError"] = "Incorrect old password.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to change password. Please try again.";
                }
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var token = Request.Cookies["JWTToken"];
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync($"ITFactoryRequests/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Request deleted successfully.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = $"Failed to delete request: {error}";
            }

            return RedirectToAction("Index");
        }
    }
}
