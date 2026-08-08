using ConferenceCheckInSystem.Models;
using ConferenceCheckInSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceCheckInSystem.Controllers
{
    [Authorize]
    public class AttendeeController : Controller
    {
        private readonly IAttendeeVisitRepository _repo;

        public AttendeeController(IAttendeeVisitRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index(string searchTerm)
        {
            var list = string.IsNullOrEmpty(searchTerm) ? _repo.GetAll() : _repo.Search(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            return View(list);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(AttendeeVisit visit)
        {
            if (!ModelState.IsValid) return View(visit);
            _repo.Add(visit);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var visit = _repo.GetById(id);
            if (visit == null) return NotFound();
            return View(visit);
        }

        [HttpPost]
        public IActionResult Edit(AttendeeVisit visit)
        {
            if (!ModelState.IsValid) return View(visit);
            _repo.Update(visit);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var visit = _repo.GetById(id);
            if (visit == null) return NotFound();
            return View(visit);
        }

        public IActionResult CheckOut(int id)
        {
            var visit = _repo.GetById(id);
            if (visit == null) return NotFound();
            visit.CheckOutTime = DateTime.Now;
            visit.Status = "Left Event";
            _repo.Update(visit);
            return RedirectToAction(nameof(Index));
        }
    }
}