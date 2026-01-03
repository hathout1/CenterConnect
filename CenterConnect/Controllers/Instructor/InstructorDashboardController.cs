using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Data.Repositories.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CenterConnect.Controllers.Instructor
{
    [Authorize(Roles = "Instructor")]
    [Route("Instructor/[controller]")]
    public class InstructorDashboardController : Controller
    {
        private readonly IInstructorService _instructorService;

        public InstructorDashboardController(IInstructorService instructorService)
        {
            _instructorService = instructorService;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var dashboardData = await _instructorService.GetDashboardDataAsync(userId);

            if (dashboardData == null)
            {
                TempData["Error"] = "Instructor profile not found.";
                return RedirectToAction("Index", "Home");
            }

            return View(dashboardData);
        }
    }
}