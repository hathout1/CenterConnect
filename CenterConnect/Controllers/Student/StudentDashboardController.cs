using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Data.Repositories.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CenterConnect.Controllers.Student
{
    [Authorize(Roles = "Student")]
    [Route("Student/[controller]")]
    public class StudentDashboardController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentDashboardController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var dashboardData = await _studentService.GetDashboardDataAsync(userId);

            if (dashboardData == null)
            {
                TempData["Error"] = "Student profile not found.";
                return RedirectToAction("Index", "Home");
            }

            return View(dashboardData);
        }
    }
}