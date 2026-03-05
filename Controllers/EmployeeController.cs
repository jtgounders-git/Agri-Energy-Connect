using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Agri_EnergyConnect.Models;

namespace Agri_EnergyConnect.Controllers
{
    // Only users with the "Employee" role can access this controller
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeeController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: /Employee
        // Lists all users and displays whether each one is a farmer or an employee
        public async Task<IActionResult> Index()
        {
            var farmers = _userManager.Users.ToList(); // Get all registered users
            var userRoles = new List<FarmerRoleViewModel>();

            // Loop through each user and determine their role
            foreach (var farmer in farmers)
            {
                var roles = await _userManager.GetRolesAsync(farmer);
                userRoles.Add(new FarmerRoleViewModel
                {
                    FarmerId = farmer.Id,
                    Email = farmer.Email,
                    IsEmployee = roles.Contains("Employee")
                });
            }

            return View(userRoles); // Pass list to view for display
        }

        // POST: /Employee/Promote
        // Promotes a selected user (Farmer) to an employee
        [HttpPost]
        public async Task<IActionResult> Promote(string id)
        {
            var farmer = await _userManager.FindByIdAsync(id);
            if (farmer != null)
            {
                await _userManager.AddToRoleAsync(farmer, "Employee");
            }

            return RedirectToAction("Index"); // Reloads the user list
        }
    }
}
