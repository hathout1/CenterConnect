using Microsoft.AspNetCore.Mvc;

namespace CenterConnect.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // If user is logged in, redirect to dashboard
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Admin", "Dashboard");
                else if (User.IsInRole("Instructor"))
                    return RedirectToAction("Instructor", "Dashboard");
                else if (User.IsInRole("Student"))
                    return RedirectToAction("Student", "Dashboard");
            }

            // Show landing page for non-authenticated users
            ViewData["Title"] = "Welcome";
            return View();
        }

       
    }
}