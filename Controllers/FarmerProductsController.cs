using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Agri_EnergyConnect.Data;
using Agri_EnergyConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;


namespace Agri_EnergyConnect.Controllers
{
    // Users must be logged in to access this controller
    [Authorize]
    public class FarmerProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FarmerProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /FarmerProducts
        // Displays products. Employees see all; Farmers see only their own.
        public async Task<IActionResult> Index(string farmerEmail, string category, string startDate, string endDate)
        {
            // Prepare queryable products
            var productsQuery = _context.FarmerProducts.AsQueryable();

            // Filter by farmer if employee and farmerEmail selected
            if (User.IsInRole("Employee") && !string.IsNullOrEmpty(farmerEmail))
            {
                productsQuery = productsQuery.Where(p => p.FarmerEmail == farmerEmail);
            }
            else if (!User.IsInRole("Employee"))
            {
                // Non-employees only see their own products
                var currentUserEmail = User.Identity.Name;
                productsQuery = productsQuery.Where(p => p.FarmerEmail == currentUserEmail);
            }

            // Filter by category if selected
            if (!string.IsNullOrEmpty(category))
            {
                productsQuery = productsQuery.Where(p => p.Category == category);
            }

            // Parse and filter by date range
            DateTime parsedStartDate;
            if (DateTime.TryParseExact(startDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedStartDate))
            {
                productsQuery = productsQuery.Where(p => p.ProductionDate >= parsedStartDate);
            }

            DateTime parsedEndDate;
            if (DateTime.TryParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedEndDate))
            {
                productsQuery = productsQuery.Where(p => p.ProductionDate <= parsedEndDate);
            }

            // Get distinct farmers and categories for dropdowns
            if (User.IsInRole("Employee"))
            {
                var farmersList = await _context.FarmerProducts
                    .Select(p => p.FarmerEmail)
                    .Distinct()
                    .OrderBy(email => email)
                    .ToListAsync();

                ViewBag.Farmers = new SelectList(farmersList.Select(f => new { Value = f, Text = f }), "Value", "Text");
            }

            var categoriesList = await _context.FarmerProducts
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Categories = new SelectList(categoriesList.Select(c => new { Value = c, Text = c }), "Value", "Text");

            // Execute query and return view
            var products = await productsQuery.ToListAsync();
            return View(products);
        }

        // GET: /FarmerProducts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var farmerProduct = await _context.FarmerProducts
                .FirstOrDefaultAsync(m => m.Id == id);

            if (farmerProduct == null) return NotFound();

            return View(farmerProduct);
        }

        // GET: /FarmerProducts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /FarmerProducts/Create
        // Creates a new product and associates it with the logged-in farmer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductName,Description,Category,Price,ProductionDate")] FarmerProduct farmerProduct)
        {
            // Automatically assign the current user's email as the product owner
            farmerProduct.FarmerEmail = User.Identity?.Name;

            if (ModelState.IsValid)
            {
                _context.Add(farmerProduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(farmerProduct);
        }

        // GET: /FarmerProducts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var farmerProduct = await _context.FarmerProducts.FindAsync(id);
            if (farmerProduct == null) return NotFound();

            return View(farmerProduct);
        }

        // POST: /FarmerProducts/Edit/5
        // Edits an existing product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FarmerEmail,ProductName,Description,Category,Price,ProductionDate")] FarmerProduct farmerProduct)
        {
            if (id != farmerProduct.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(farmerProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FarmerProductExists(farmerProduct.Id)) return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(farmerProduct);
        }

        // GET: /FarmerProducts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var farmerProduct = await _context.FarmerProducts
                .FirstOrDefaultAsync(m => m.Id == id);

            if (farmerProduct == null) return NotFound();

            return View(farmerProduct);
        }

        // POST: /FarmerProducts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var farmerProduct = await _context.FarmerProducts.FindAsync(id);

            if (farmerProduct != null)
            {
                _context.FarmerProducts.Remove(farmerProduct);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Utility method to check if a product exists by ID
        private bool FarmerProductExists(int id)
        {
            return _context.FarmerProducts.Any(e => e.Id == id);
        }
    }
}
