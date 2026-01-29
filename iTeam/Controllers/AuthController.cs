using System.Text.Json;
using iTeam.Models.Auth;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

public class AuthController : Controller
{
    private readonly HttpClient _httpClient;

    public AuthController()
    {
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://itnation-api-836130517543.us-central1.run.app/api/")
        };
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.Password != model.ConfirmPassword)
        {
            TempData["Error"] = "Passwords do not match.";
            return View(model);
        }

        var apiModel = new
        {
            fullName = model.FullName,
            username = model.Username,
            password = model.Password
        };

        var response = await _httpClient.PostAsJsonAsync("Account/register", apiModel);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Registration successful! Please log in.";
            return RedirectToAction("Login");
        }
        // Read the actual error from API response
        string errorMessage = "Registration failed. Please check your input.";

        if (response.Content != null)
        {
            var responseContent = await response.Content.ReadAsStringAsync();

            try
            {
                using var doc = JsonDocument.Parse(responseContent);

                // Handle the format: { "$values": [ { "code": "...", "description": "..." } ] }
                if (doc.RootElement.TryGetProperty("$values", out var valuesElement) &&
                    valuesElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var errorElement in valuesElement.EnumerateArray())
                    {
                        if (errorElement.TryGetProperty("code", out var codeElement) &&
                            codeElement.ValueKind == JsonValueKind.String)
                        {
                            string code = codeElement.GetString();
                            string description = errorElement.TryGetProperty("description", out var descElement)
                                ? descElement.GetString() ?? ""
                                : "";

                            if (code.Equals("DuplicateUserName", StringComparison.OrdinalIgnoreCase))
                            {
                                errorMessage = "Username is already taken. Please try another one.";
                                break;
                            }
                            else
                            {
                                // Use the first non-duplicate error as fallback
                                if (errorMessage == "Registration failed. Please check your input." && !string.IsNullOrEmpty(description))
                                {
                                    errorMessage = description;
                                }
                            }
                        }
                    }
                }
                // Optional: fallback for other formats (e.g., { "message": "..." })
                else if (doc.RootElement.TryGetProperty("message", out var messageElement))
                {
                    errorMessage = messageElement.GetString() ?? errorMessage;
                }
            }
            catch (System.Text.Json.JsonException)
            {
                // Fallback to raw content if JSON is invalid
                errorMessage = responseContent.Length > 200
                    ? responseContent[..200] + "..."
                    : responseContent;
            }
        }

        TempData["Error"] = errorMessage;
        return View(model);
    }


    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var response = await _httpClient.PostAsJsonAsync("Account/login", model);
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<LoginResponse>(json);
            var token = result?.Token?.Result;

            if (!string.IsNullOrEmpty(token))
            {
                HttpContext.Response.Cookies.Append("JWTToken", token, new CookieOptions
                {
                    
                    HttpOnly = true, // Prevents access via JavaScript (secure against XSS)
                    Secure = true,   // Only send over HTTPS
                    SameSite = SameSiteMode.Strict, // Prevents CSRF
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                }); return RedirectToAction("Index", "Home");
            }
        }

        TempData["Error"] = "Invalid login attempt.";
        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        // Remove the JWT token cookie
        Response.Cookies.Delete("JWTToken");

        // Optionally clear any session data
        HttpContext.Session.Clear();

        // Redirect to login page
        return RedirectToAction("Login");
    }


    public IActionResult PolicyAndTerms()
    {
        return View();
    }
}
