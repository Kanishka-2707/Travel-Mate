
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Travel_Mate.Data;

namespace Travel_Mate.Controllers
{
    public class HotelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? location,
            DateTime? checkIn,
            DateTime? checkOut,
            int guests = 2)
        {
            var hotels = _context.Hotels.AsQueryable();

            if (!string.IsNullOrWhiteSpace(location))
            {
                hotels = hotels.Where(h =>
                    h.Location.Contains(location) ||
                    h.Name.Contains(location));
            }

            ViewBag.Location = location;
            ViewBag.CheckIn = checkIn;
            ViewBag.CheckOut = checkOut;
            ViewBag.Guests = guests;

            return View(await hotels.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null)
            {
                return NotFound();
            }

            return View(hotel);
        }
    }
}
