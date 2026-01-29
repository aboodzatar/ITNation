using iTeam.Models;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace iTeam.Controllers
{
    [Authorize]
    public class DoctorsController : Controller
    {

        private readonly HttpClient _httpClient;

        public DoctorsController()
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

        [HttpGet]
        public IActionResult Index()
        {
            return View();
            /*
                    public async Task<IActionResult> Index()

             
            try
            {
                // Get JWT Token from Cookie if needed (optional)
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync("Doctors");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Failed to load doctors.";
                    return View(new List<Doctor>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var doctors = JsonConvert.DeserializeObject<List<Doctor>>(json);

                return View(doctors);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while fetching doctors.";
                return View(new List<Doctor>());
            }
            */
        }


        // GET: /Doctors
        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> AllDoctors()
        {
            try
            {
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync("Doctors");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Failed to load doctors.";
                    return View(new List<Doctor>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var doctors = JsonConvert.DeserializeObject<List<Doctor>>(json);

                return View(doctors);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while fetching doctors.";
                return View(new List<Doctor>());
            }
        }

        // GET: /Doctors/Create
        [HttpGet]
        [Authorize(Roles = "Admin")]

        public IActionResult Create()
        {
            return View();
        }

        // POST: /Doctors/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Create(Doctor doctor)
        {
            try
            {
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var json = JsonConvert.SerializeObject(doctor);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("Doctors", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Doctor created successfully.";
                    return RedirectToAction("AllDoctors");
                }

                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = $"Failed to create doctor. {error}";
                return View(doctor);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View(doctor);
            }
        }

        // GET: /Doctors/Edit/5
        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int id)
        {
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"Doctors/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load doctor details.";
                return RedirectToAction("AllDoctors");
            }

            var json = await response.Content.ReadAsStringAsync();
            var doctor = JsonConvert.DeserializeObject<Doctor>(json);

            return View(doctor);
        }

        // POST: /Doctors/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int id, Doctor doctor)
        {
            try
            {
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var json = JsonConvert.SerializeObject(doctor);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"Doctors/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Doctor updated successfully.";
                    return RedirectToAction("AllDoctors");
                }

                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = $"Failed to update doctor. {error}";
                return View(doctor);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View(doctor);
            }
        }

        // POST: /Doctors/Delete/5
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.DeleteAsync($"Doctors/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Doctor deleted successfully.";
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = $"Failed to delete doctor. {error}";
                }

                return RedirectToAction("AllDoctors");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return RedirectToAction("AllDoctors");
            }
        }

    }
}
