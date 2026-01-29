using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace iTeam.Controllers
{
    [Authorize]
    public class StudyPlansController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
