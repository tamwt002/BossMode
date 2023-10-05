using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data;
using RestaurantApp.Models;
using System.Globalization;
using System.Text.Json;

namespace RestaurantApp.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = _context.ApplicationUser.Find(userId);

            var applicationDbContext = _context.Booking.Include(b => b.Restaurant).Where(b => b.UserId == userId);

            DateTime currentDateTime = DateTime.Now;
            DateTime thisMonthStartDate = new DateTime(currentDateTime.Year, currentDateTime.Month, 1);
            DateTime thisMonthEndDate = thisMonthStartDate.AddMonths(1).AddSeconds(-1);
            DateTime lastMonthStartDate = thisMonthStartDate.AddMonths(-1).AddSeconds(-1);
            DateTime lastMonthEnDate = lastMonthStartDate.AddMonths(1).AddSeconds(-1);

            ViewBag.visitsThisMonth = _context.Visit.Where(v => v.VisitedAt >= thisMonthStartDate && v.VisitedAt <= thisMonthEndDate)
                .Where(v => v.UserId == userId).ToList();

            ViewBag.visitsLastMonth = _context.Visit.Where(v => v.VisitedAt >= lastMonthStartDate && v.VisitedAt <= lastMonthEnDate)
                .Where(v => v.UserId == userId).ToList();

            ViewBag.totalVisits = _context.Visit.Where(v => v.UserId == userId).Count();

            ViewBag.points = user.Point;

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Bookings/Details/5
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

        // GET: Bookings/Create
        public IActionResult Create(string? RestaurantId)
        {
            ViewData["RestaurantId"] = RestaurantId;

            ViewData["Banquets"] = JsonSerializer.Serialize(_context.Banquet.ToList());

            var restaurants = _context.Restaurant
                .OrderBy(c => c.Name)
                .ToList();

            ViewData["Restaurants"] = JsonSerializer.Serialize(restaurants);

            ViewData["restaurantList"] = new SelectList(restaurants,
                                    nameof(Restaurant.Id),
                                    nameof(Restaurant.Name));
            return View();
        }

        // POST: Bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FirstName,LastName,Phone,Address,Date,Time, SpecialRequirementList,Banquet, NumberOfPeople,RestaurantId")] Booking booking,
            string[] specialRequirements
        )
        {
            Console.WriteLine(specialRequirements);
            IEnumerable<ModelError> allErrors = ModelState.Values.SelectMany(v => v.Errors);
            if (ModelState.IsValid)
            {
                if (User.Identity != null && User.Identity.IsAuthenticated)
                {
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    booking.UserId = userId;
                }
                string dateString = booking.Date + " " + booking.Time;
                booking.DateTime = DateTime.ParseExact(dateString, "dd/MM/yyyy h:mmtt", CultureInfo.InvariantCulture);

                //booking.SpecialRequirements = string.Join(", ", specialRequirements);

                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Success));
            }

            ViewData["Banquets"] = JsonSerializer.Serialize(_context.Banquet.ToList());

            var restaurants = _context.Restaurant
                .OrderBy(c => c.Name)
                .ToList();

            ViewData["Restaurants"] = JsonSerializer.Serialize(restaurants);

            ViewData["restaurantList"] = new SelectList(restaurants,
                                    nameof(Restaurant.Id),
                                    nameof(Restaurant.Name));


            return View(booking);
        }

        // GET: Bookings
        public async Task<IActionResult> Success()
        {
            return View();
        }


        private bool BookingExists(int id)
        {
          return (_context.Booking?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
