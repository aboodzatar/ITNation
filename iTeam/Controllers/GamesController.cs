using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace iTeam.Controllers
{
    [Authorize]
    public class GamesController : Controller
    {
        public IActionResult BinaryHexChallenge()
        {
            return View();
        }

        public IActionResult TicTacToe()
        {
            return View();
        }

        public IActionResult GuessTheNumber()
        {
            return View();
        }

        public IActionResult RockPaperScissors()
        {
            return View();
        }

        public IActionResult IPSubnettingQuiz()
        {
            return View();
        }
    }
}