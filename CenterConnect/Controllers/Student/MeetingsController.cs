using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Data.Repositories.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CenterConnect.Controllers.Student
{
    [Authorize(Roles = "Student")]
    [Route("Student/[controller]")]
    //[Area("Student")]
    public class MeetingsController : Controller
    {
        private readonly IStudentService _studentService;

        public MeetingsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _studentService.GetStudentByUserIdAsync(userId);

            if (student == null)
            {
                TempData["Error"] = "Student profile not found.";
                return RedirectToAction("Index", "StudentDashboard");
            }

            var meetings = await _studentService.GetMyMeetingsAsync(student.Id);
            return View(meetings);
        }
    }
}