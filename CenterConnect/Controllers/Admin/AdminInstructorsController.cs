using CenterConnect.Data;
using CenterConnect.Data.Repositories.Interfaces;
using InstructorEntity = CenterConnect.Models.Entities.Instructor;
using CenterConnect.Models.Entities;
using CenterConnect.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CenterConnect.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    [Authorize(Roles = "Admin")]
    public class AdminInstructorsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AdminInstructorsController> _logger;

        public AdminInstructorsController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IUnitOfWork unitOfWork,
            ILogger<AdminInstructorsController> logger)
        {
            _userManager = userManager;
            _context = context;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var instructors = await _context.Instructors
                .Include(i => i.User)
                .Include(i => i.InstructorCourses)
                    .ThenInclude(ic => ic.Course)
                .ToListAsync();

            return View(instructors);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateInstructorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateInstructorViewModel model)
        {
            _logger.LogInformation($"Creating instructor: {model.Email}");

            // CRITICAL: Remove ProfilePicture from validation - it's optional
            ModelState.Remove("ProfilePicture");
            ModelState.Remove("CurrentProfilePictureUrl");
            ModelState.Remove("Id");

            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                _logger.LogWarning($"Validation failed: {errors}");
                TempData["Error"] = $"Please fix the following errors: {errors}";
                return View(model);
            }

            try
            {
                // Check if email already exists
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    TempData["Error"] = "This email is already registered.";
                    return View(model);
                }

                // Default profile picture
                string profilePictureUrl = "/images/default-profile.jpg";

                // Only process profile picture if uploaded
                if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
                {
                    profilePictureUrl = await SaveProfilePictureAsync(model.ProfilePicture);
                    if (profilePictureUrl == null)
                    {
                        TempData["Error"] = "Invalid profile picture. Please use JPG, PNG, or GIF files (max 5MB).";
                        return View(model);
                    }
                }

                // Create user account
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastName.Trim(),
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    TempData["Error"] = $"Failed to create account: {errors}";
                    return View(model);
                }

                // Assign Instructor role
                var roleResult = await _userManager.AddToRoleAsync(user, "Instructor");
                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user); // Rollback
                    TempData["Error"] = "Failed to assign instructor role.";
                    return View(model);
                }

                // Create Instructor profile
                var instructor = new InstructorEntity
                {
                    UserId = user.Id,
                    Bio = string.IsNullOrWhiteSpace(model.Bio) ? "Welcome to my profile" : model.Bio.Trim(),
                    Expertise = string.IsNullOrWhiteSpace(model.Expertise) ? "General Teaching" : model.Expertise.Trim(),
                    Education = string.IsNullOrWhiteSpace(model.Education) ? "Not specified" : model.Education.Trim(),
                    YearsOfExperience = model.YearsOfExperience,
                    IsAvailable = true,
                    OfficeLocation = "TBD",
                    PhoneNumber = "",
                    ProfilePictureUrl = profilePictureUrl
                };

                await _unitOfWork.Instructors.AddAsync(instructor);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation($"Instructor created successfully: {user.Email}");
                TempData["Success"] = "Instructor created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating instructor");

                // Cleanup
                try
                {
                    var userToDelete = await _userManager.FindByEmailAsync(model.Email);
                    if (userToDelete != null)
                        await _userManager.DeleteAsync(userToDelete);
                }
                catch { }

                TempData["Error"] = $"Error creating instructor: {ex.Message}";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
            {
                TempData["Error"] = "Instructor not found.";
                return RedirectToAction(nameof(Index));
            }

            var model = new CreateInstructorViewModel
            {
                Id = id, // ⭐ ADD THIS - Critical for proper binding
                FirstName = instructor.User.FirstName,
                LastName = instructor.User.LastName,
                Email = instructor.User.Email,
                Bio = instructor.Bio,
                Expertise = instructor.Expertise,
                Education = instructor.Education,
                YearsOfExperience = instructor.YearsOfExperience,
                CurrentProfilePictureUrl = instructor.ProfilePictureUrl
            };

            return View(model);
        }

        // ============================================
        // FIXED Edit POST Method
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateInstructorViewModel model)
        {
            _logger.LogInformation($"Editing instructor ID: {id}");

            // Verify ID matches
            if (id != model.Id)
            {
                TempData["Error"] = "Invalid instructor ID.";
                return RedirectToAction(nameof(Index));
            }

            var instructor = await _context.Instructors
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
            {
                TempData["Error"] = "Instructor not found.";
                return RedirectToAction(nameof(Index));
            }

            // Remove fields not needed for edit
            ModelState.Remove("Password");
            ModelState.Remove("ConfirmPassword");
            ModelState.Remove("Email");
            ModelState.Remove("ProfilePicture");
            ModelState.Remove("CurrentProfilePictureUrl");

            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                _logger.LogWarning($"Validation errors: {errors}");
                TempData["Error"] = $"Validation errors: {errors}";
                model.CurrentProfilePictureUrl = instructor.ProfilePictureUrl;
                return View(model);
            }

            try
            {
                // Handle profile picture upload (optional)
                if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
                {
                    var newPictureUrl = await SaveProfilePictureAsync(model.ProfilePicture);
                    if (newPictureUrl == null)
                    {
                        TempData["Error"] = "Invalid profile picture. Please use JPG, PNG, or GIF files (max 5MB).";
                        model.CurrentProfilePictureUrl = instructor.ProfilePictureUrl;
                        return View(model);
                    }

                    // Delete old picture if it's not the default
                    if (!string.IsNullOrEmpty(instructor.ProfilePictureUrl) &&
                        instructor.ProfilePictureUrl != "/images/default-profile.jpg")
                    {
                        DeleteOldProfilePicture(instructor.ProfilePictureUrl);
                    }

                    instructor.ProfilePictureUrl = newPictureUrl;
                }

                // Update user fields
                instructor.User.FirstName = model.FirstName.Trim();
                instructor.User.LastName = model.LastName.Trim();

                // Update instructor fields
                instructor.Bio = string.IsNullOrWhiteSpace(model.Bio)
                    ? "Welcome to my profile"
                    : model.Bio.Trim();
                instructor.Expertise = string.IsNullOrWhiteSpace(model.Expertise)
                    ? "General Teaching"
                    : model.Expertise.Trim();
                instructor.Education = string.IsNullOrWhiteSpace(model.Education)
                    ? "Not specified"
                    : model.Education.Trim();
                instructor.YearsOfExperience = model.YearsOfExperience;

                // Save changes
                await _userManager.UpdateAsync(instructor.User);
                _unitOfWork.Instructors.Update(instructor);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation($"Instructor updated successfully: ID {id}");
                TempData["Success"] = "Instructor updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating instructor {id}");
                TempData["Error"] = $"Error updating instructor: {ex.Message}";
                model.CurrentProfilePictureUrl = instructor.ProfilePictureUrl;
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var instructor = await _context.Instructors
                    .Include(i => i.User)
                    .Include(i => i.InstructorCourses)
                    .Include(i => i.Questions)
                    .Include(i => i.Meetings)
                    .Include(i => i.Availability)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (instructor == null)
                {
                    TempData["Error"] = "Instructor not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Delete profile picture if it's not default
                if (instructor.ProfilePictureUrl != "/images/default-profile.jpg")
                {
                    DeleteOldProfilePicture(instructor.ProfilePictureUrl);
                }

                // Delete related records
                if (instructor.Availability?.Any() == true)
                    _context.InstructorAvailabilities.RemoveRange(instructor.Availability);

                if (instructor.Meetings?.Any() == true)
                    _context.Meetings.RemoveRange(instructor.Meetings);

                if (instructor.Questions?.Any() == true)
                    _context.Questions.RemoveRange(instructor.Questions);

                if (instructor.InstructorCourses?.Any() == true)
                    _context.InstructorCourses.RemoveRange(instructor.InstructorCourses);

                await _context.SaveChangesAsync();

                _context.Instructors.Remove(instructor);
                await _context.SaveChangesAsync();

                var user = await _userManager.FindByIdAsync(instructor.UserId);
                if (user != null)
                    await _userManager.DeleteAsync(user);

                TempData["Success"] = "Instructor deleted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting instructor");
                TempData["Error"] = $"Error deleting instructor: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // ========================================
        // HELPER METHODS
        // ========================================

        private async Task<string> SaveProfilePictureAsync(IFormFile file)
        {
            try
            {
                // Validate file size (5MB max)
                if (file.Length > 5 * 1024 * 1024)
                {
                    _logger.LogWarning("File size exceeds 5MB");
                    return null;
                }

                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    _logger.LogWarning($"Invalid file type: {fileExtension}");
                    return null;
                }

                // Create uploads folder if it doesn't exist
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique filename
                var uniqueFileName = $"{Guid.NewGuid():N}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                _logger.LogInformation($"Profile picture saved: {uniqueFileName}");
                return $"/uploads/profiles/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving profile picture");
                return null;
            }
        }

        private void DeleteOldProfilePicture(string pictureUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(pictureUrl) || pictureUrl == "/images/default-profile.jpg")
                    return;

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot",
                    pictureUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    _logger.LogInformation($"Deleted old profile picture: {filePath}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not delete old profile picture");
            }
        }
    }
}