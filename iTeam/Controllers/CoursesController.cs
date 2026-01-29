using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using iTeam.Models.Courses;
using Newtonsoft.Json;
using iTeam.DTOs;
using iTeam.Models;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace iTeam.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CoursesController : Controller
    {
        private readonly HttpClient _httpClient;

        public CoursesController()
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
        public async Task<IActionResult> Index()
        {
            try
            {
                // Get JWT Token from Cookie
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                // Set Authorization header
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Call API to get courses
                var response = await _httpClient.GetAsync("Courses");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Failed to load courses.";
                    return View(new List<CourseModel>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<List<CourseModel>>(json);

                // For each course, check if it's favorite
                foreach (var course in result)
                {
                    var favResponse = await _httpClient.GetAsync($"MyCourses/isfavorite/{course.CourseId}");
                    if (favResponse.IsSuccessStatusCode)
                    {
                        var favJson = await favResponse.Content.ReadAsStringAsync();
                        course.IsFavorite = JsonConvert.DeserializeObject<bool>(favJson);
                    }
                }

                return View(result);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while fetching courses.";
                return View(new List<CourseModel>());
            }
        }


        [HttpGet]
        public async Task<IActionResult> Info(int courseId)
        {
            try
            {
                // Get JWT Token from Cookie
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                // Set Authorization header
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Call API to get course details
                var response = await _httpClient.GetAsync($"Courses/{courseId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var course = JsonConvert.DeserializeObject<CourseModel>(json);
                    return View(course);
                }

                TempData["Error"] = "Failed to load course details.";
                return View(new CourseModel());
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred while fetching course details: {ex.Message}";
                return View(new CourseModel());
            }
        }


        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(int courseId)
        {
            // Get JWT Token from Cookie
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");


            var dto = new { CourseId = courseId };
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PostAsJsonAsync("MyCourses", dto);

            if (response.IsSuccessStatusCode)
            {
                // optional: TempData["Message"] = await response.Content.ReadAsStringAsync();
                return RedirectToAction("Index"); // or wherever you want to go
            }

            return StatusCode((int)response.StatusCode);
        }

        [HttpGet]
        public async Task<IActionResult> MyCourses()
        {
            try
            {
                // Get JWT Token from Cookie
                if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                    return RedirectToAction("Login", "Auth");

                // Set Authorization header
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Call API to get current user's courses
                var response = await _httpClient.GetAsync("MyCourses");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Failed to load your courses.";
                    return View("MyCourses", new List<CourseModel>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var myCoursesDto = JsonConvert.DeserializeObject<List<MyCourseDto>>(json);

                // Convert to CourseModel list
                var courses = myCoursesDto.Select(dto => new CourseModel
                {
                    Department = dto.Course.Department,
                    WhatsAppGroupLink = dto.Course.WhatsAppGroupLink,
                    AdvSection = dto.Course.AdvSection,
                    CourseId = dto.CourseId,
                    Name = dto.Course.Name,
                    Description = dto.Course.Description,
                    Resources = dto.Course.Resources,
                    IsFavorite = dto.IsFavorite
                }).ToList();

                return View("MyCourses", courses);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while fetching your courses.";
                return View("MyCourses", new List<CourseModel>());
            }
        }

        [HttpGet("create")]
        [Authorize(Roles = "Admin")]

        public IActionResult Create()
{
    return View();
}

[HttpPost("create")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Create(CourseFormModel model)
{
    if (!Request.Cookies.TryGetValue("JWTToken", out string token))
        return RedirectToAction("Login", "Auth");

    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    var json = JsonConvert.SerializeObject(model, Formatting.Indented);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var response = await _httpClient.PostAsync("Courses", content);

    if (response.IsSuccessStatusCode)
    {
        TempData["Success"] = "Course created successfully.";
        return RedirectToAction("AllCourses");
    }

    var error = await response.Content.ReadAsStringAsync();
    TempData["Error"] = $"Failed to create course. {error}";
    return View(model);
}


        [HttpGet("all")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> AllCourses()
        {
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("Courses");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load courses.";
                return View(new List<CourseModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var courses = JsonConvert.DeserializeObject<List<CourseModel>>(json);

            return View(courses);
        }

        [HttpGet("edit/{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> EditCourse(int id)
        {
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"Courses/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load course for editing.";
                return RedirectToAction("AllCourses");
            }

            var json = await response.Content.ReadAsStringAsync();
            var course = JsonConvert.DeserializeObject<CourseFormModel>(json);

            return View("EditCourse", course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync($"Courses/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Course deleted successfully.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = $"Failed to delete course: {error}";
            }

            return RedirectToAction("AllCourses");
        }


        [HttpPost("update")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> UpdateCourse(CourseFormModel model)
        {
            if (!Request.Cookies.TryGetValue("JWTToken", out string token))
                return RedirectToAction("Login", "Auth");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(model, Formatting.Indented);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"Courses/{model.CourseId}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Course updated successfully.";
                return RedirectToAction("AllCourses");
            }

            var error = await response.Content.ReadAsStringAsync();
            TempData["Error"] = $"Failed to update course: {error}";

            return View("EditCourse", model);
        }
    }
}