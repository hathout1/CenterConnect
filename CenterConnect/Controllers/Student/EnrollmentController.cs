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
    public class EnrollmentController : Controller
    {
        private readonly IStudentService _studentService;

        public EnrollmentController(IStudentService studentService)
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

            var courses = await _studentService.GetAvailableCoursesAsync(student.Id);
            return View(courses);
        }

        [HttpPost("Enroll")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _studentService.GetStudentByUserIdAsync(userId);

            if (student == null)
            {
                TempData["Error"] = "Student profile not found.";
                return RedirectToAction("Index");
            }

            var result = await _studentService.EnrollInCourseAsync(student.Id, courseId);

            if (result)
            {
                TempData["Success"] = "Successfully enrolled in the course!";
            }
            else
            {
                TempData["Error"] = "Unable to enroll. You may already be enrolled in this course.";
            }

            return RedirectToAction("Index");
        }
    }

}
