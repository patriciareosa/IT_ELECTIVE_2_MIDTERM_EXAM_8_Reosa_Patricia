using ConferenceCheckInSystem.Models;   // ← ITO ANG SAGOT! KAILANGAN ITO!
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ConferenceCheckInSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}