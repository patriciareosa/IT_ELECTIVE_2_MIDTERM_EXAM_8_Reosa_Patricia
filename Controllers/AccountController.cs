using ConferenceCheckInSystem.Models;
using ConferenceCheckInSystem.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ConferenceCheckInSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepo;

        public AccountController(IUserRepository userRepository)
        {
            _userRepo = userRepository;
        }

        public IActionResult Register()
        {
            return View("~/Views/Home/Register.cshtml");
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid)
                return View("Register", user);

            if (_userRepo.GetUserByUsername(user.Username!) != null)
            {
                ModelState.AddModelError("Username", "Username already exists");
                return View("Register", user);
            }

            _userRepo.AddUser(user);
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View("Login");
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _userRepo.GetUserByUsername(username);
            if (user == null || user.Password != password)
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View("Login");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim("FullName", user.FirstName + " " + user.LastName)
            };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);
            HttpContext.SignInAsync("Cookies", principal);

            return RedirectToAction("Index", "Attendee");
        }

        public IActionResult Logout()
        {
            HttpContext.SignOutAsync("Cookies");
            return RedirectToAction("Index", "Home");
        }
    }
}