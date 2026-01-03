using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CenterConnect.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            // Redirect users to their role-specific dashboard
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "AdminDashboard");
            }
            if (User.IsInRole("Instructor"))
            {
                return RedirectToAction("Index", "InstructorDashboard");
            }
            if (User.IsInRole("Student"))
            {
                return RedirectToAction("Index", "StudentDashboard");
            }

            // If no role found, redirect to login
            return RedirectToAction("Login", "Account");
        }
    }
}