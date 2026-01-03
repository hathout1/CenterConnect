using CenterConnect.Data;
using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.Entities;
using StudentEntity = CenterConnect.Models.Entities.Student;
using CenterConnect.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CenterConnect.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminStudentsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public AdminStudentsController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _context = context;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .ToListAsync();

            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Student");

                    var student = new StudentEntity
                    {
                        UserId = user.Id,
                        StudentNumber = model.StudentNumber,
                        EnrollmentDate = DateTime.Now,
                        IsActive = true
                    };

                    await _unitOfWork.Students.AddAsync(student);
                    await _unitOfWork.SaveAsync();

                    TempData["Success"] = "Student created successfully!";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var student = await _context.Students
                    .Include(s => s.User)
                    .Include(s => s.Enrollments)
                    .Include(s => s.Questions)
                    .Include(s => s.Meetings)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (student == null)
                {
                    TempData["Error"] = "Student not found.";
                    return RedirectToAction(nameof(Index));
                }

                // CRITICAL FIX: Delete related records BEFORE deleting the user
                // 1. Delete Meetings
                if (student.Meetings != null && student.Meetings.Any())
                {
                    _context.Meetings.RemoveRange(student.Meetings);
                }

                // 2. Delete Questions
                if (student.Questions != null && student.Questions.Any())
                {
                    _context.Questions.RemoveRange(student.Questions);
                }

                // 3. Delete Enrollments
                if (student.Enrollments != null && student.Enrollments.Any())
                {
                    _context.Enrollments.RemoveRange(student.Enrollments);
                }

                // 4. Save changes to delete related records first
                await _context.SaveChangesAsync();

                // 5. Now delete the Student record
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();

                // 6. Finally delete the User
                var user = await _userManager.FindByIdAsync(student.UserId);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }

                TempData["Success"] = "Student deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting student: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .Include(s => s.Questions)
                    .ThenInclude(q => q.Instructor)
                        .ThenInclude(i => i.User)
                .Include(s => s.Meetings)
                    .ThenInclude(m => m.Instructor)
                        .ThenInclude(i => i.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }
    }
}
