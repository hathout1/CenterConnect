using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.ViewModels.Student;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CenterConnect.Controllers.Student
{
    [Authorize(Roles = "Student")]
    [Route("Student/[controller]")]
    public class QuestionController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<QuestionController> _logger;

        public QuestionController(IStudentService studentService, ILogger<QuestionController> logger)
        {
            _studentService = studentService;
            _logger = logger;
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

            var questions = await _studentService.GetMyQuestionsAsync(student.Id);
            return View(questions);
        }

        [HttpGet("Ask")]
        public async Task<IActionResult> Ask()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _studentService.GetStudentByUserIdAsync(userId);

            if (student == null)
            {
                TempData["Error"] = "Student profile not found.";
                return RedirectToAction("Index", "StudentDashboard");
            }

            var instructors = await _studentService.GetInstructorsAsync();

            var model = new AskQuestionViewModel
            {
                StudentId = student.Id,
                AvailableInstructors = instructors.Select(i => new InstructorOption
                {
                    Id = i.InstructorId,
                    Name = i.Name
                }).ToList(),
                AvailableCourses = new List<CourseOption>() // Empty initially - will load via AJAX
            };

            return View(model);
        }

        // API endpoint for cascading dropdown - returns only enrolled courses
        [HttpGet("GetInstructorCourses")]
        public async Task<IActionResult> GetInstructorCourses(int instructorId)
        {
            try
            {
                // Get current student
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var student = await _studentService.GetStudentByUserIdAsync(userId);

                if (student == null)
                {
                    _logger.LogWarning("Student not found when loading instructor courses");
                    return Json(new List<object>());
                }

                _logger.LogInformation($"Loading enrolled courses for student {student.Id} with instructor {instructorId}");

                // Get courses where student is enrolled AND instructor teaches
                var courses = await _studentService.GetInstructorCoursesAsync(instructorId, student.Id);

                var result = courses.Select(c => new
                {
                    id = c.CourseId,
                    code = c.CourseCode,
                    name = c.CourseName
                }).ToList();

                _logger.LogInformation($"Found {result.Count} enrolled courses for student {student.Id} with instructor {instructorId}");

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading courses for instructor {instructorId}");
                return Json(new List<object>());
            }
        }

        [HttpPost("Ask")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask(AskQuestionViewModel model)
        {
            _logger.LogInformation($"Ask question POST - StudentId: {model.StudentId}, InstructorId: {model.InstructorId}, CourseId: {model.CourseId}");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                _logger.LogWarning($"Validation failed: {string.Join(", ", errors)}");
                TempData["Error"] = $"Please correct the errors and try again.";

                // IMPORTANT: Reload the dropdown data before returning the view
                await ReloadQuestionFormData(model);
                return View(model);
            }

            try
            {
                var result = await _studentService.AskQuestionAsync(model);

                if (result)
                {
                    _logger.LogInformation("Question submitted successfully");
                    TempData["Success"] = "Question submitted successfully! The instructor will review it soon.";
                    return RedirectToAction("Index");
                }

                _logger.LogError("Failed to submit question");
                TempData["Error"] = "Failed to submit question. Please try again.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting question");
                TempData["Error"] = $"Error: {ex.Message}";
            }

            // Reload data on failure
            await ReloadQuestionFormData(model);
            return View(model);
        }
        private async Task ReloadQuestionFormData(AskQuestionViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _studentService.GetStudentByUserIdAsync(userId);

            if (student != null)
            {
                // Load all instructors
                var instructors = await _studentService.GetInstructorsAsync();

                model.StudentId = student.Id;
                model.AvailableInstructors = instructors.Select(i => new InstructorOption
                {
                    Id = i.InstructorId,
                    Name = i.Name
                }).ToList();

                // If an instructor was selected, reload their courses
                if (model.InstructorId > 0)
                {
                    var courses = await _studentService.GetInstructorCoursesAsync(model.InstructorId, student.Id);
                    model.AvailableCourses = courses.Select(c => new CourseOption
                    {
                        Id = c.CourseId,
                        Code = c.CourseCode,
                        Name = c.CourseName
                    }).ToList();
                }
                else
                {
                    model.AvailableCourses = new List<CourseOption>();
                }
            }
        }

    }
}