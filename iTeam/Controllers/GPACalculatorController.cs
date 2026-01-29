using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace iTeam.Controllers
{
    [Authorize]
    public class GPACalculatorController : Controller
    {
        public IActionResult Index()
        { 
            return View();
        }
    }
}
