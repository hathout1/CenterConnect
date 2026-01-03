using CenterConnect.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CenterConnect.Controllers.Instructor
{
    [Authorize(Roles = "Instructor")]
    [Route("Instructor/[controller]")]
    public class MyCoursesController : Controller
    {
        private readonly IInstructorService _instructorService;

        public MyCoursesController(IInstructorService instructorService)
        {
            _instructorService = instructorService;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _instructorService.GetInstructorByUserIdAsync(userId);

            if (instructor == null)
            {
                TempData["Error"] = "Instructor profile not found.";
                return RedirectToAction("Index", "InstructorDashboard");
            }

            var courses = await _instructorService.GetInstructorCoursesAsync(instructor.Id);
            return View(courses);
        }
    }
}