using EventEase.Data;
using EventEase.Models;
using EventEase.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.Bookings
                .Include(b => b.Event)
                    .ThenInclude(e => e.Venue)
                .OrderByDescending(b => b.Id)
                .ToListAsync();

            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new BookingCreateVM
            {
                EventList = _context.Events
                    .Include(e => e.Venue)
                    .OrderBy(e => e.EventDate)
                    .Select(e => new SelectListItem
                    {
                        Value = e.Id.ToString(),
                        Text = $"{e.Name} ({e.EventDate:dd MMM yyyy}) - {e.Venue.Name}"
                    })
                    .ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateVM vm)
        {
            // Repopulate dropdown every time
            vm.EventList = _context.Events
                .Include(e => e.Venue)
                .OrderBy(e => e.EventDate)
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = $"{e.Name} ({e.EventDate:dd MMM yyyy}) - {e.Venue.Name}"
                })
                .ToList();

            if (!ModelState.IsValid)
                return View(vm);

            // Load event + venue
            var ev = await _context.Events
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.Id == vm.EventId!.Value);

            if (ev == null)
            {
                ModelState.AddModelError(nameof(vm.EventId), "Selected event was not found.");
                return View(vm);
            }

            // Capacity validation: venue capacity minus already booked attendees
            var alreadyBooked = await _context.Bookings
                .Where(b => b.EventId == ev.Id)
                .SumAsync(b => (int?)b.Attendees) ?? 0;

            var remaining = ev.Venue.Capacity - alreadyBooked;

            if (vm.Attendees > remaining)
            {
                ModelState.AddModelError(nameof(vm.Attendees),
                    $"Not enough capacity. Remaining: {remaining} (Venue capacity: {ev.Venue.Capacity}, Already booked: {alreadyBooked}).");
                return View(vm);
            }

            // Save
            var booking = new Booking
            {
                EventId = ev.Id,
                CustomerName = vm.CustomerName,
                CustomerEmail = vm.CustomerEmail,
                Attendees = vm.Attendees,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}