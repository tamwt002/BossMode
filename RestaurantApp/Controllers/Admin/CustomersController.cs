using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data;
using RestaurantApp.Models;
using RestaurantApp.ViewModels;

namespace RestaurantApp.Controllers.Admin
{
    [Route("admin/customers")]
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Customers
        [Route("")]
        public async Task<IActionResult> Index(string? SearchText)
        {
            DateTime currentDateTime = DateTime.Now;
            DateTime thisMonthStartDate = new DateTime(currentDateTime.Year, currentDateTime.Month, 1);
            DateTime thisMonthEndDate = thisMonthStartDate.AddMonths(1).AddSeconds(-1);
            DateTime lastMonthStartDate = thisMonthStartDate.AddMonths(-1).AddSeconds(-1);
            DateTime lastMonthEnDate = lastMonthStartDate.AddMonths(1).AddSeconds(-1);

            var applicationDbContext = _context.ApplicationUser.Include(a => a.Restaurant)
                .Select(c => new AdminCustomerDetailViewModel {
                    Customer = c,
                    VisitsThisMonth = c.Visits.Where(v => v.VisitedAt >= thisMonthStartDate && v.VisitedAt <= thisMonthEndDate).ToList(),
                    VisitsLastMonth = c.Visits.Where(v => v.VisitedAt >= lastMonthStartDate && v.VisitedAt <= lastMonthEnDate).ToList(),
                })
                .Where(c => !c.Customer.Email.StartsWith("manager_"));

            if (!string.IsNullOrWhiteSpace(SearchText)) {
                applicationDbContext = applicationDbContext
                    .Where(c => 
                        c.Customer.FirstName.ToLower().Contains(SearchText.ToLower()) ||
                        c.Customer.LastName.ToLower().Contains(SearchText.ToLower()) ||
                        c.Customer.Email.ToLower().Contains(SearchText.ToLower()) ||
                        c.Customer.PhoneNumber.Contains(SearchText)
                    );

                ViewBag.SearchText = SearchText;
            }



            return View("~/Views/Admin/Customers/Index.cshtml", await applicationDbContext.ToListAsync());
        }

        // GET: Customers/Details/5
        [Route("{id}")]
        public async Task<IActionResult> Details(string id)
        {
            if (id == null || _context.ApplicationUser == null)
            {
                return NotFound();
            }

            var applicationUser = await _context.ApplicationUser
                .Include(a => a.Restaurant)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (applicationUser == null)
            {
                return NotFound();
            }

            return View(applicationUser);
        }

        // GET: Customers/Edit/5
        [Route("edit/{id}")]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null || _context.ApplicationUser == null)
            {
                return NotFound();
            }

            var applicationUser = await _context.ApplicationUser.FindAsync(id);
            if (applicationUser == null)
            {
                return NotFound();
            }
            ViewData["RestaurantId"] = new SelectList(_context.Restaurant, "Id", "Id", applicationUser.RestaurantId);
            return View("~/Views/Admin/Customers/Edit.cshtml", applicationUser);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("edit/{id}")]
        public async Task<IActionResult> Edit(string id, ApplicationUser model)
        {
            var user = _context.ApplicationUser.Find(id);

            if (user == null)
            {
                return NotFound();
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Point = model.Point;

            try
            {
                _context.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ApplicationUserExists(user.Id))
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

        [HttpPost]
        [Route("{id}/confirm_visit")]
        public async Task<IActionResult> ConfirmVisit(string id, string UserId) {
            var visit = new Visit
            {
                UserId = UserId
            };

            _context.Add(visit);
            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(Index));
        }

        private bool ApplicationUserExists(string id)
        {
          return (_context.ApplicationUser?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
