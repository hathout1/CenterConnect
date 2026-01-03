using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.ViewModels.Instructor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CenterConnect.Controllers.Instructor
{
    [Authorize(Roles = "Instructor")]
    [Route("Instructor/[controller]")]
    public class ProfileController : Controller
    {
        private readonly IInstructorService _instructorService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            IInstructorService instructorService,
            IWebHostEnvironment webHostEnvironment,
            ILogger<ProfileController> logger)
        {
            _instructorService = instructorService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _instructorService.GetInstructorByUserIdAsync(userId);

            if (instructor == null)
                return NotFound();

            var model = new InstructorProfileViewModel
            {
                InstructorId = instructor.Id,
                Bio = instructor.Bio,
                Expertise = instructor.Expertise,
                Education = instructor.Education,
                YearsOfExperience = instructor.YearsOfExperience,
                ProfilePictureUrl = instructor.ProfilePictureUrl
            };

            return View(model);
        }

        [HttpPost("")]
        [HttpPost("Index")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(InstructorProfileViewModel model)
        {
            // Remove ProfilePicture validation if no file uploaded
            if (model.ProfilePicture == null)
            {
                ModelState.Remove("ProfilePicture");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please correct the validation errors.";
                _logger.LogWarning("Model validation failed");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning($"Validation error: {error.ErrorMessage}");
                }
                return View(model);
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var existingInstructor = await _instructorService.GetInstructorByUserIdAsync(userId);

                if (existingInstructor == null)
                {
                    TempData["Error"] = "Instructor profile not found.";
                    return RedirectToAction("Index", "Home");
                }

                // Preserve existing profile picture if no new one uploaded
                if (model.ProfilePicture == null || model.ProfilePicture.Length == 0)
                {
                    model.ProfilePictureUrl = existingInstructor.ProfilePictureUrl;
                    _logger.LogInformation("No new profile picture uploaded, keeping existing one");
                }
                else
                {
                    // Handle new file upload
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "profiles");

                    // Create directory if it doesn't exist
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                        _logger.LogInformation($"Created uploads directory: {uploadsFolder}");
                    }

                    // Validate file size (5MB max)
                    if (model.ProfilePicture.Length > 5 * 1024 * 1024)
                    {
                        TempData["Error"] = "File size must be less than 5MB.";
                        return View(model);
                    }

                    // Validate file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(model.ProfilePicture.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        TempData["Error"] = "Only JPG, PNG, and GIF files are allowed.";
                        return View(model);
                    }

                    // Delete old profile picture if exists
                    if (!string.IsNullOrEmpty(existingInstructor.ProfilePictureUrl))
                    {
                        var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, existingInstructor.ProfilePictureUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                            _logger.LogInformation($"Deleted old profile picture: {oldFilePath}");
                        }
                    }

                    // Generate unique filename
                    var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Save file
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ProfilePicture.CopyToAsync(fileStream);
                    }

                    // Update URL
                    model.ProfilePictureUrl = $"/uploads/profiles/{uniqueFileName}";
                    _logger.LogInformation($"Profile picture uploaded: {model.ProfilePictureUrl}");
                }

                // Ensure InstructorId is set
                model.InstructorId = existingInstructor.Id ;

                // Log the data being sent
                _logger.LogInformation($"Updating profile for InstructorId: {model.InstructorId}");
                _logger.LogInformation($"Bio: {model.Bio}");
                _logger.LogInformation($"Expertise: {model.Expertise}");
                _logger.LogInformation($"Education: {model.Education}");
                _logger.LogInformation($"Years: {model.YearsOfExperience}");
                _logger.LogInformation($"ProfilePictureUrl: {model.ProfilePictureUrl}");

                var result = await _instructorService.UpdateProfileAsync(model);

                if (result)
                {
                    TempData["Success"] = "Profile updated successfully!";
                    _logger.LogInformation("Profile updated successfully");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Failed to update profile. Please try again.";
                    _logger.LogError("UpdateProfileAsync returned false");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");
                TempData["Error"] = $"Error: {ex.Message}";
            }

            // Reload instructor data on failure
            var userId2 = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _instructorService.GetInstructorByUserIdAsync(userId2);

            if (instructor != null)
            {
                model.InstructorId = instructor.Id;
                model.Bio = instructor.Bio ?? model.Bio;
                model.Expertise = instructor.Expertise ?? model.Expertise;
                model.Education = instructor.Education ?? model.Education;
                model.YearsOfExperience = instructor.YearsOfExperience;
                model.ProfilePictureUrl = instructor.ProfilePictureUrl ?? model.ProfilePictureUrl;
            }

            return View(model);
        }
    }
}