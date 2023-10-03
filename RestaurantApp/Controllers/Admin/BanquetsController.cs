using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data;
using RestaurantApp.Models;
using System.Security.Claims;

namespace RestaurantApp.Controllers.Admin
{
    [Route("admin/banquets")]
    public class BanquetsController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BanquetsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Banquets
        [Route("")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            var restaurant = await _context.Restaurant
                .FirstOrDefaultAsync(m => m.Id == user.RestaurantId);

            var applicationDbContext = _context.Banquet
                .Where(b => b.RestaurantId == restaurant.Id)
                .Include(b => b.Restaurant);
            return View("~/Views/Admin/Banquets/Index.cshtml", await applicationDbContext.ToListAsync());
        }

        [Route("{id}")]
        // GET: Banquets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Banquet == null)
            {
                return NotFound();
            }

            var banquet = await _context.Banquet
                .Include(b => b.Restaurant)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (banquet == null)
            {
                return NotFound();
            }

            return View(banquet);
        }


        [Route("create")]
        // GET: Banquets/Create
        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            var restaurant = await _context.Restaurant
                .FirstOrDefaultAsync(m => m.Id == user.RestaurantId);

            ViewData["RestaurantId"] = restaurant.Id;
            return View("~/Views/Admin/Banquets/Create.cshtml");
        }

        // POST: Banquets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Route("create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,RestaurantId")] Banquet banquet)
        {
            if (ModelState.IsValid)
            {
                _context.Add(banquet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            var restaurant = await _context.Restaurant
                .FirstOrDefaultAsync(m => m.Id == user.RestaurantId);

            ViewData["RestaurantId"] = restaurant.Id;
            return View("~/Views/Admin/Banquets/Create.cshtml", banquet);
        }

        // GET: Banquets/Edit/5
        [Route("edit/{id}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Banquet == null)
            {
                return NotFound();
            }

            var banquet = await _context.Banquet.FindAsync(id);
            if (banquet == null)
            {
                return NotFound();
            }
            ViewData["RestaurantId"] = new SelectList(_context.Restaurant, "Id", "Id", banquet.RestaurantId);
            return View("~/Views/Admin/Banquets/Edit.cshtml", banquet);
        }

        // POST: Banquets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Route("edit/{id}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,RestaurantId")] Banquet banquet)
        {
            if (id != banquet.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(banquet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BanquetExists(banquet.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["RestaurantId"] = new SelectList(_context.Restaurant, "Id", "Id", banquet.RestaurantId);
            return View("~/Views/Admin/Banquets/Edit.cshtml", banquet);
        }

        [Route("delete/{id}")]
        // GET: Banquets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Banquet == null)
            {
                return NotFound();
            }

            var banquet = await _context.Banquet
                .Include(b => b.Restaurant)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (banquet == null)
            {
                return NotFound();
            }

            return View("~/Views/Admin/Banquets/Delete.cshtml", banquet);
        }

        // POST: Banquets/Delete/5
        [Route("delete/{id}")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Banquet == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Banquet'  is null.");
            }
            var banquet = await _context.Banquet.FindAsync(id);
            if (banquet != null)
            {
                _context.Banquet.Remove(banquet);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BanquetExists(int id)
        {
          return (_context.Banquet?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
