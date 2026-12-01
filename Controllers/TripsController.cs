
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Travel_Mate.Data;
using Travel_Mate.Models;
using System.Security.Claims;

namespace Travel_Mate.Controllers
{
    public class TripsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TripsController(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<IActionResult> Index(
    string searchString,
    decimal? maxBudget,
    string sortOrder,
    bool favoritesOnly = false)
        

        {
            var trips = _context.Trips.AsQueryable();
            if (favoritesOnly)
            {
                trips = trips.Where(t => t.IsFavorite);
            }

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                trips = trips.Where(t =>
                    t.Title.Contains(searchString) ||
                    t.Destination.Contains(searchString));
            }

            if (maxBudget.HasValue)
            {
                trips = trips.Where(t => t.Budget <= maxBudget.Value);
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["MaxBudget"] = maxBudget;
            switch (sortOrder)
            {
                case "budget_asc":
                    trips = trips.OrderBy(t => t.Budget);
                    break;

                case "budget_desc":
                    trips = trips.OrderByDescending(t => t.Budget);
                    break;
            }

            ViewBag.SortOrder = sortOrder;

            return View(await trips.ToListAsync());
        }

        public async Task<IActionResult> Dashboard()
        {
            var trips = await _context.Trips.ToListAsync();
            var today = DateTime.Today;

            ViewBag.TotalTrips = trips.Count;
            ViewBag.TotalBudget = trips.Sum(t => t.Budget);

            ViewBag.UpcomingTrips = trips.Count(t =>
                t.StartDate.Date > today);

            ViewBag.CompletedTrips = trips.Count(t =>
                t.EndDate.Date < today);

            ViewBag.OngoingTrips = trips.Count(t =>
                t.StartDate.Date <= today &&
                t.EndDate.Date >= today);

            // Hotel booking statistics
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var bookings = await _context.Bookings
                .Include(b => b.Hotel)
                .Where(b => b.ApplicationUserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            ViewBag.TotalBookings = bookings.Count;

            ViewBag.UpcomingStays = bookings.Count(b =>
                b.CheckIn.Date >= today);

            ViewBag.RecentBookings = bookings.Take(3).ToList();

            return View();
        }
       




        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Trip trip)
        {
            if (ModelState.IsValid)
            {
                _context.Trips.Add(trip);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var trip = await _context.Trips.FindAsync(id);

            if (trip == null)
            {
                return NotFound();
            }

            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var trip = await _context.Trips.FindAsync(id);

            if (trip == null)
            {
                return NotFound();
            }

            return View(trip);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var trip = await _context.Trips.FindAsync(id);

            if (trip == null)
            {
                return NotFound();
            }

            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Trip trip)
        {
            if (id != trip.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Trips.Update(trip);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(trip);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            var trip = await _context.Trips.FindAsync(id);

            if (trip == null)
            {
                return NotFound();
            }

            trip.IsFavorite = !trip.IsFavorite;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
