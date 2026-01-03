using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.ViewModels.Instructor;
using CenterConnect.Data.Repositories.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CenterConnect.Controllers.Instructor
{
    [Authorize(Roles = "Instructor")]
    [Route("Instructor/[controller]")]
    //[Area("Instructor")]
    public class AvailabilityController : Controller
    {
        private readonly IInstructorService _instructorService;

        public AvailabilityController(IInstructorService instructorService)
        {
            _instructorService = instructorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _instructorService.GetInstructorByUserIdAsync(userId);

            if (instructor == null)
                return NotFound();

            var availabilities = await _instructorService.GetAvailabilityAsync(instructor.Id);

            // If no availability exists, create default empty slots for all days
            if (!availabilities.Any())
            {
                availabilities = Enumerable.Range(0, 7).Select(day => new AvailabilityViewModel
                {
                    DayOfWeek = day,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(17, 0, 0),
                    IsAvailable = false
                }).ToList();
            }

            return View(availabilities);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(List<AvailabilityViewModel> model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _instructorService.GetInstructorByUserIdAsync(userId);

            if (instructor == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                var result = await _instructorService.UpdateAvailabilityAsync(model, instructor.Id);

                if (result)
                {
                    TempData["Success"] = "Availability updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to update availability.";
            }

            return View(model);
        }
    }
}