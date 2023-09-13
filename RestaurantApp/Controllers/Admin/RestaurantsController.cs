using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data;
using RestaurantApp.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace RestaurantApp.Controllers.Admin
{
    [Route("admin/restaurants")]
    public class RestaurantsController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RestaurantsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: admin/restaurants
        [Route("")]
        public async Task<IActionResult> Index()
        {
              return _context.Restaurant != null ?
                          View("~/Views/Admin/Restaurants/Index.cshtml", await _context.Restaurant.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.Restaurant'  is null.");
        }

        // GET: admin/restaurants/edit/5
        [Route("my")]
        public async Task<IActionResult> Edit()
        {
            if (_context.Restaurant == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            var restaurant = await _context.Restaurant
                .FirstOrDefaultAsync(m => m.Id == user.RestaurantId);
            if (restaurant == null)
            {
                return NotFound();
            }
            return View("~/Views/Admin/Restaurants/Edit.cshtml", restaurant);
        }

        // POST: admin/restaurants/edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Route("my")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,OpeningDayList,OpeningHourList,Capacity")] Restaurant restaurant)
        {
            if (id != restaurant.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(restaurant);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RestaurantExists(restaurant.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Edit));
            }
            return View("~/Views/Admin/Restaurants/Edit.cshtml", restaurant);
        }

        // GET: admin/restaurants/Details/5
        [Route("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Restaurant == null)
            {
                return NotFound();
            }

            var restaurant = await _context.Restaurant
                .FirstOrDefaultAsync(m => m.Id == id);
            if (restaurant == null)
            {
                return NotFound();
            }

            return View(restaurant);
        }

        private bool RestaurantExists(int id)
        {
          return (_context.Restaurant?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
