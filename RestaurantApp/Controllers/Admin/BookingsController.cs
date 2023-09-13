using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers.Admin
{
    [Route("admin/bookings")]
    public class BookingsController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Bookings
        [Route("")]
        public async Task<IActionResult> Index(string? SearchDate)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var DateFormat = "yyyy'-'MM'-'dd";
            ViewData["SearchDate"] = SearchDate == null ? DateTime.Now.ToString(DateFormat) : SearchDate;
            var applicationDbContext = _context.Booking.Include(b => b.Restaurant)
                .Where(b => b.DateTime.Date == DateTime.Parse((string)ViewData["SearchDate"]))
                .Where(b => b.Restaurant.Staffs.Where(s => s.Id == userId).Count() > 0)
                .OrderBy(b => b.DateTime);
            return View("~/Views/Admin/Bookings/Index.cshtml", await applicationDbContext.ToListAsync());
        }

        // GET: Bookings/Details/5
        [Route("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Booking == null)
            {
                return NotFound();
            }

            var booking = await _context.Booking
                .Include(b => b.Restaurant)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        private bool BookingExists(int id)
        {
          return (_context.Booking?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
