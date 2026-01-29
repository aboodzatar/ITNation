using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using iTeam.Models;
using System.Text;
using iTeam.Helpers;
using iTeam.DTOs;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;

namespace iTeam.Controllers
{
    [Authorize]
    public class ITFactoryController : Controller
    {

        private readonly HttpClient _httpClient;

        public ITFactoryController()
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
            // Get JWT Token from Cookie if needed (optional)
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);


            var response = await _httpClient.GetAsync("ITFactoryRequests/status/Approved");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var requests = JsonConvert.DeserializeObject<List<ITFactoryRequest>>(jsonData);
                return View(requests);
            }

            ViewBag.Error = "Failed to load IT Factory requests.";
            return View(new List<ITFactoryRequest>());
        }

        [HttpPost]
        public async Task<IActionResult> CreateRequest(ITFactoryRequest request)
        {
            try
            {
                // Validate model state
                if (request == null || !ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Invalid request data.";
                    return RedirectToAction("Index");
                }

                // Get JWT Token from Cookie
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                

                // Set Authorization header
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Set server-side fields
                var apiRequest = new ITFactoryRequest
                {
                    RequestType = request.RequestType,
                    Title = request.Title,
                    Details = request.Details,
                    WhatsAppLink = request.WhatsAppLink,

                    // Set default values
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    AdminNotes = null,

                    // Conditional fields
                    IsLost = request.RequestType == "LostFound" ? request.IsLost : true,
                    MaterialLink = (request.RequestType == "ExchangeCourses" || request.RequestType == "StudyMaterial")
                                    ? request.MaterialLink : null
                };

                var userId = JwtHelper.GetUserIdFromJwt(token);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();


                apiRequest.UserId = userId;

                var jsonContent = JsonConvert.SerializeObject(apiRequest);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Send POST request to API
                var response = await _httpClient.PostAsync("ITFactoryRequests", content);

                if (response.IsSuccessStatusCode)
                {
                    if (request.RequestType == "StudyMaterial")
                    {
                        TempData["SuccessMessage"] = "Your request has been submitted successfully.";
                        return RedirectToAction("Index", "Home");
                    }
                    TempData["SuccessMessage"] = "Your request has been submitted successfully.";
                    return RedirectToAction("Index");
                }

                var errorText = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = $"Failed to submit request: {errorText}";
                if(request.RequestType == "StudyMaterial")
                {
                    return RedirectToAction("Index", "Home");
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return RedirectToAction("Index");
            }
        }


        // GET: /ITFactory/AllRequests
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> AllRequests()
        {
            // Get JWT Token from Cookie
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("ITFactoryRequests");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();

                try
                {
                    var requests = JsonConvert.DeserializeObject<List<ITFactoryRequest>>(jsonData);
                    return View(requests);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Error parsing response: " + ex.Message;
                    return View(new List<ITFactoryRequest>());
                }
            }

            ViewBag.Error = $"Failed to load requests. Status code: {response.StatusCode}";
            return View(new List<ITFactoryRequest>());
        }

        // POST: /ITFactory/UpdateRequestStatus/{id}
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> UpdateRequestStatus(int id, UpdateStatusDto dto)
        {
            try
            {
                var token = Request.Cookies["JWTToken"];
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"ITFactoryRequests/update-status/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Request status updated successfully.";
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Failed to update status: {error}";
                }

                return RedirectToAction("AllRequests");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return RedirectToAction("AllRequests");
            }
        }

        // POST: /ITFactory/DeleteAllRejectedRequests
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteAllRejectedRequests()
        {
            try
            {
                var token = Request.Cookies["JWTToken"];
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.DeleteAsync("ITFactoryRequests/delete-rejected");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "All rejected requests deleted successfully.";
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Failed to delete rejected requests: {error}";
                }

                return RedirectToAction("AllRequests");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return RedirectToAction("AllRequests");
            }
        }
    


}
}
