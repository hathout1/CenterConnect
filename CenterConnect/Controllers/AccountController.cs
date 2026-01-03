using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CenterConnect.Models.Entities;
using InstructorEntity = CenterConnect.Models.Entities.Instructor;
using StudentEntity = CenterConnect.Models.Entities.Student;
using CenterConnect.Models.ViewModels;
using CenterConnect.Data.Repositories.Interfaces;

namespace CenterConnect.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork,
            RoleManager<IdentityRole> roleManager,
            ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _roleManager = roleManager;
            _logger = logger;
        }

        // ==================== REGISTER ====================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Clear instructor fields if registering as Student
            if (model.Role == "Student")
            {
                model.Bio = null;
                model.Expertise = null;
                model.Education = null;
                model.YearsOfExperience = 0;
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Registration failed: Invalid model state");

                // Log validation errors for debugging
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new {
                        Field = x.Key,
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToList();

                foreach (var error in errors)
                {
                    _logger.LogError($"Validation - Field: {error.Field}, Errors: {string.Join(", ", error.Errors)}");
                }

                return View(model);
            }

            try
            {
                _logger.LogInformation($"Starting registration for {model.Email} as {model.Role}");

                // Check if email already exists
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    _logger.LogWarning($"Registration failed: Email {model.Email} already exists");
                    ModelState.AddModelError("Email", "This email is already registered.");
                    ViewBag.ErrorMessage = "This email is already registered.";
                    return View(model);
                }

                // Validate role
                if (string.IsNullOrEmpty(model.Role) || (model.Role != "Instructor" && model.Role != "Student"))
                {
                    _logger.LogWarning($"Registration failed: Invalid role {model.Role}");
                    ModelState.AddModelError("Role", "Please select a valid role.");
                    ViewBag.ErrorMessage = "Please select a valid role.";
                    return View(model);
                }

                // Create user
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailConfirmed = true
                };

                _logger.LogInformation($"Creating user account for {model.Email}");
                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    _logger.LogError($"User creation failed for {model.Email}");
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError($"Identity error: {error.Code} - {error.Description}");
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    ViewBag.ErrorMessage = "Failed to create user account. Please check the errors below.";
                    return View(model);
                }

                _logger.LogInformation($"User account created successfully for {model.Email} with ID: {user.Id}");

                // Ensure role exists
                if (!await _roleManager.RoleExistsAsync(model.Role))
                {
                    _logger.LogInformation($"Creating role: {model.Role}");
                    var roleResult = await _roleManager.CreateAsync(new IdentityRole(model.Role));
                    if (!roleResult.Succeeded)
                    {
                        _logger.LogError($"Failed to create role: {model.Role}");
                        throw new Exception($"Failed to create role: {model.Role}");
                    }
                }

                // Assign role to user
                _logger.LogInformation($"Assigning role {model.Role} to user {model.Email}");
                var addRoleResult = await _userManager.AddToRoleAsync(user, model.Role);
                if (!addRoleResult.Succeeded)
                {
                    _logger.LogError($"Failed to assign role {model.Role} to user {model.Email}");
                    foreach (var error in addRoleResult.Errors)
                    {
                        _logger.LogError($"Role assignment error: {error.Description}");
                    }
                    throw new Exception("Failed to assign user role");
                }

                // Create role-specific profile
                if (model.Role == "Instructor")
                {
                    _logger.LogInformation($"Creating Instructor profile for {model.Email}");

                    var instructor = new InstructorEntity
                    {
                        UserId = user.Id,
                        Bio = string.IsNullOrWhiteSpace(model.Bio) ? "Welcome to my profile" : model.Bio,
                        Expertise = string.IsNullOrWhiteSpace(model.Expertise) ? "General Teaching" : model.Expertise,
                        Education = string.IsNullOrWhiteSpace(model.Education) ? "Not specified" : model.Education,
                        YearsOfExperience = model.YearsOfExperience,
                        IsAvailable = true,
                        OfficeLocation = "TBD",
                        PhoneNumber = "",
                        ProfilePictureUrl = ""
                    };

                    await _unitOfWork.Instructors.AddAsync(instructor);
                    _logger.LogInformation($"Instructor profile created for {model.Email}");
                }
                else if (model.Role == "Student")
                {
                    _logger.LogInformation($"Creating Student profile for {model.Email}");

                    var studentNumber = $"STU{DateTime.Now:yyyyMMddHHmmss}";

                    var student = new StudentEntity
                    {
                        UserId = user.Id,
                        StudentNumber = studentNumber,
                        EnrollmentDate = DateTime.Now,
                        IsActive = true
                    };

                    await _unitOfWork.Students.AddAsync(student);
                    _logger.LogInformation($"Student profile created with number: {studentNumber}");
                }

                // Save to database
                _logger.LogInformation($"Saving changes to database for {model.Email}");
                var saveResult = await _unitOfWork.SaveAsync();
                _logger.LogInformation($"Database save completed. Rows affected: {saveResult}");

                if (saveResult <= 0)
                {
                    _logger.LogWarning($"No rows affected when saving profile for {model.Email}");
                }

                // Success!
                _logger.LogInformation($"✅ Registration completed successfully for {model.Email} as {model.Role}");
                TempData["Success"] = "Account created successfully! Please sign in.";
                return RedirectToAction(nameof(Login));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Registration failed with exception for {model.Email}");

                // Attempt to clean up the user if it was created
                try
                {
                    var userToDelete = await _userManager.FindByEmailAsync(model.Email);
                    if (userToDelete != null)
                    {
                        await _userManager.DeleteAsync(userToDelete);
                        _logger.LogInformation($"Cleaned up user account for {model.Email} after failed registration");
                    }
                }
                catch (Exception cleanupEx)
                {
                    _logger.LogError(cleanupEx, $"Failed to cleanup user {model.Email} after registration error");
                }

                ModelState.AddModelError(string.Empty, "An unexpected error occurred during registration. Please try again.");
                ViewBag.ErrorMessage = $"Registration failed: {ex.Message}";
                return View(model);
            }
        }

        // ==================== LOGIN ====================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = null)
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Login failed: Invalid model state");
                return View(model);
            }

            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    _logger.LogWarning($"Login failed: User not found for email {model.Email}");
                    ModelState.AddModelError(string.Empty, "Invalid email or password.");
                    ViewBag.ErrorMessage = "Invalid email or password.";
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(
                    user.UserName,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"✅ User {model.Email} logged in successfully");

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "Dashboard");
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning($"Login failed: Account locked out for {model.Email}");
                    ModelState.AddModelError(string.Empty, "This account has been locked out.");
                    ViewBag.ErrorMessage = "This account has been locked out.";
                    return View(model);
                }

                _logger.LogWarning($"Login failed: Invalid password for {model.Email}");
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Login failed with exception for {model.Email}");
                ModelState.AddModelError(string.Empty, "An error occurred during login.");
                ViewBag.ErrorMessage = "An error occurred during login. Please try again.";
                return View(model);
            }
        }

        // ==================== LOGOUT ====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var userEmail = User.Identity?.Name ?? "Unknown";
            await _signInManager.SignOutAsync();
            _logger.LogInformation($"User {userEmail} logged out");
            return RedirectToAction(nameof(Login));
        }

        // ==================== ACCESS DENIED ====================

        [HttpGet]
        public IActionResult AccessDenied()
        {
            _logger.LogWarning($"Access denied for user {User.Identity?.Name ?? "Anonymous"}");
            return View();
        }
    }
}