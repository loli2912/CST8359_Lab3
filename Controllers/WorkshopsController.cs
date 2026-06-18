using Microsoft.AspNetCore.Mvc;
using WorkshopRSVP.Models;

namespace WorkshopRSVP.Controllers
{
    public class WorkshopsController : Controller
    {
        // In-memory storage shared across requests
        private static List<Rsvp> _registrations = new List<Rsvp>();

        // GET: /Workshops
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Workshops/RsvpForm
        public IActionResult RsvpForm()
        {
            return View();
        }

        // POST: /Workshops/Confirm
        [HttpPost]
        public IActionResult Confirm(Rsvp model)
        {
            if (!ModelState.IsValid)
            {
                return View("RsvpForm", model);
            }

            _registrations.Add(model);

            ViewData["Message"] = $"Thanks for registering, {model.FullName}!";

            return View(model);
        }

        // GET: /Workshops/Registrations
        public IActionResult Registrations()
        {
            return View(_registrations);
        }
    }
}