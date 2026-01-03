using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.ViewModels.Instructor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CenterConnect.Controllers.Instructor
{
    [Authorize(Roles = "Instructor")]
    public class QuestionQueueController : Controller
    {
        private readonly IInstructorService _instructorService;
        private readonly ILogger<QuestionQueueController> _logger;

        public QuestionQueueController(IInstructorService instructorService, ILogger<QuestionQueueController> logger)
        {
            _instructorService = instructorService;
            _logger = logger;
        }

        [HttpGet]
        [Route("Instructor/QuestionQueue")]
        [Route("Instructor/QuestionQueue/Index")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _instructorService.GetInstructorByUserIdAsync(userId);

            if (instructor == null)
                return NotFound();

            var questions = await _instructorService.GetQuestionQueueAsync(instructor.Id);
            return View(questions);
        }

        [HttpGet]
        [Route("Instructor/QuestionQueue/Schedule/{id}")]
        public async Task<IActionResult> Schedule(int id)
        {
            _logger.LogInformation($"GET Schedule called with id: {id}");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _instructorService.GetInstructorByUserIdAsync(userId);

            if (instructor == null)
            {
                _logger.LogError("Instructor not found");
                return NotFound();
            }

            var questions = await _instructorService.GetQuestionQueueAsync(instructor.Id);
            var question = questions.FirstOrDefault(q => q.QuestionId == id);

            if (question == null)
            {
                _logger.LogError($"Question with id {id} not found");
                return NotFound();
            }

            var model = new ScheduleMeetingViewModel
            {
                QuestionId = question.QuestionId,
                InstructorId = instructor.Id,
                StudentId = question.StudentId,
                StudentName = question.StudentName,
                QuestionText = question.QuestionText,
                ScheduledDate = DateTime.Now.AddDays(1),
                Duration = 30
            };

            _logger.LogInformation($"Schedule model created: QuestionId={model.QuestionId}, StudentId={model.StudentId}");
            return View(model);
        }

        [HttpPost]
        [Route("Instructor/QuestionQueue/Schedule/{id?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SchedulePost(int? id, ScheduleMeetingViewModel model)
        {
            _logger.LogInformation("=== POST Schedule called ===");
            _logger.LogInformation($"QuestionId: {model.QuestionId}");
            _logger.LogInformation($"InstructorId: {model.InstructorId}");
            _logger.LogInformation($"StudentId: {model.StudentId}");
            _logger.LogInformation($"ModelState.IsValid: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                _logger.LogWarning($"Validation errors: {string.Join(", ", errors)}");

                TempData["Error"] = "Validation failed: " + string.Join(", ", errors);
                return RedirectToAction("Schedule", new { id = model.QuestionId });
            }

            _logger.LogInformation("Calling ScheduleMeetingAsync...");
            var result = await _instructorService.ScheduleMeetingAsync(model);
            _logger.LogInformation($"ScheduleMeetingAsync result: {result}");

            if (result)
            {
                _logger.LogInformation("Meeting scheduled successfully!");
                TempData["Success"] = "Meeting scheduled successfully!";
                return RedirectToAction(nameof(Index));
            }

            _logger.LogError("Failed to schedule meeting");
            TempData["Error"] = "Failed to schedule meeting. Please try again.";
            return RedirectToAction("Schedule", new { id = model.QuestionId });
        }
    }
}