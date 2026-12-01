
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Travel_Mate.Data;
using Travel_Mate.Models;
using Travel_Mate.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Travel_Mate.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int hotelId)
        {
            var hotel = await _context.Hotels.FindAsync(hotelId);

            if (hotel == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);

            var model = new BookingViewModel
            {
                HotelId = hotel.Id,
                GuestName = user?.FullName ?? "",
                GuestEmail = user?.Email ?? "",
                CheckIn = DateTime.Today.AddDays(1),
                CheckOut = DateTime.Today.AddDays(2),
                NumberOfGuests = 1
            };

            ViewBag.Hotel = hotel;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel model)
        {
            var hotel = await _context.Hotels.FindAsync(model.HotelId);

            if (hotel == null)
                return NotFound();

            if (model.CheckIn.Date < DateTime.Today)
                ModelState.AddModelError("CheckIn",
                    "Check-in cannot be in the past.");

            if (model.CheckOut.Date <= model.CheckIn.Date)
                ModelState.AddModelError("CheckOut",
                    "Check-out must be after check-in.");

            if (!ModelState.IsValid)
            {
                ViewBag.Hotel = hotel;
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            int nights = (model.CheckOut.Date - model.CheckIn.Date).Days;

            var booking = new Booking
            {
                BookingReference = Guid.NewGuid().ToString("N")
                    .Substring(0, 10).ToUpper(),

                HotelId = hotel.Id,
                ApplicationUserId = user.Id,
                GuestName = model.GuestName,
                GuestEmail = model.GuestEmail,
                CheckIn = model.CheckIn,
                CheckOut = model.CheckOut,
                NumberOfGuests = model.NumberOfGuests,
                TotalPrice = hotel.PricePerNight * nights,
                BookingDate = DateTime.Now
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction("Confirmation",
                new { id = booking.Id });
        }
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            var userId = _userManager.GetUserId(User);

            var bookings = await _context.Bookings
                .Include(b => b.Hotel)
                .Where(b => b.ApplicationUserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = _userManager.GetUserId(User);

            var booking = await _context.Bookings
                .Include(b => b.Hotel)
                .FirstOrDefaultAsync(b =>
                    b.Id == id && b.ApplicationUserId == userId);

            if (booking == null)
                return NotFound();

            return View(booking);
        }
    }
}
