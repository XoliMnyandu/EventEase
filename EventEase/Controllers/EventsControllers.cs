using EventEase.Data;
using EventEase.Models;
using EventEase.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var eventsList = await _context.Events
                .Include(e => e.Venue)
                .ToListAsync();

            return View(eventsList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new EventCreateVM
            {
                Venues = _context.Venues
                    .Select(v => new SelectListItem { Value = v.Id.ToString(), Text = v.Name })
                    .ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventCreateVM vm)
        {
            // ✅ always repopulate dropdown on POST
            vm.Venues = _context.Venues
                .Select(v => new SelectListItem { Value = v.Id.ToString(), Text = v.Name })
                .ToList();

            // ✅ Debug: if it still fails, this shows exactly what posted
            // var postedVenue = Request.Form["VenueId"].ToString();

            if (!ModelState.IsValid)
                return View(vm);

            var entity = new Event
            {
                Name = vm.Name,
                EventDate = vm.EventDate,
                VenueId = vm.VenueId!.Value
            };

            _context.Events.Add(entity);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}