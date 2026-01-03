using CenterConnect.Data;
using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.Entities;
using CenterConnect.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CenterConnect.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    [Authorize(Roles = "Admin")]
    public class AdminCoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public AdminCoursesController(ApplicationDbContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.InstructorCourses)
                    .ThenInclude(ic => ic.Instructor)
                        .ThenInclude(i => i.User)
                .ToListAsync();

            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = new SelectList(
                await _context.Departments.ToListAsync(),
                "Id",
                "Name");

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseViewModel courseViewModel)
        {
            if (!ModelState.IsValid)
            {
                var allErrors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                TempData["Error"] = string.Join(" | ", allErrors);

                // 🧩 Refill the dropdown again before returning the view
                ViewBag.Departments = new SelectList(
                    await _context.Departments.ToListAsync(),
                    "Id",
                    "Name",
                    courseViewModel.DepartmentId
                );

                return View(courseViewModel);
            }

            var course = new Course
            {
                Name = courseViewModel.Name,
                Code = courseViewModel.Code,
                Credits = courseViewModel.Credits,
                Description = courseViewModel.Description,
                DepartmentId = courseViewModel.DepartmentId,
                IsActive = true
            };

            await _unitOfWork.Courses.AddAsync(course);
            await _unitOfWork.SaveAsync();

            TempData["Success"] = "Course created successfully!";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
                return NotFound();

            var model = new CourseViewModel
            {
                Id = course.Id,
                Name = course.Name,
                Code = course.Code,
                Description = course.Description,
                DepartmentId = course.DepartmentId,
                Credits = course.Credits,
                IsActive = course.IsActive
            };

            ViewBag.Departments = new SelectList(
                await _context.Departments.ToListAsync(),
                "Id",
                "Name",
                model.DepartmentId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var course = await _unitOfWork.Courses.GetByIdAsync(id);
                    if (course == null)
                        return NotFound();

                    course.Name = model.Name;
                    course.Code = model.Code;
                    course.Description = model.Description;
                    course.DepartmentId = model.DepartmentId;
                    course.Credits = model.Credits;
                    course.IsActive = model.IsActive;

                    _unitOfWork.Courses.Update(course);
                    await _unitOfWork.SaveAsync();

                    TempData["Success"] = "Course updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error updating course: {ex.Message}";
                }
            }

            ViewBag.Departments = new SelectList(
                await _context.Departments.ToListAsync(),
                "Id",
                "Name",
                model.DepartmentId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.InstructorCourses)
                    .Include(c => c.Enrollments)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (course != null)
                {
                    // Delete related records first
                    if (course.InstructorCourses != null && course.InstructorCourses.Any())
                    {
                        _context.InstructorCourses.RemoveRange(course.InstructorCourses);
                    }

                    if (course.Enrollments != null && course.Enrollments.Any())
                    {
                        _context.Enrollments.RemoveRange(course.Enrollments);
                    }

                    await _context.SaveChangesAsync();

                    // Now delete the course
                    _unitOfWork.Courses.Delete(course);
                    await _unitOfWork.SaveAsync();

                    TempData["Success"] = "Course deleted successfully!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting course: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> AssignInstructor(int id)
        {
            try
            {
                // Get course
                var course = await _context.Courses
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (course == null)
                {
                    TempData["Error"] = "Course not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Get available instructors
                var instructors = await _context.Instructors
                    .Include(i => i.User)
                    .Where(i => i.IsAvailable)
                    .Select(i => new InstructorOption
                    {
                        Id = i.Id,
                        Name = $"{i.User.FirstName} {i.User.LastName}",
                        Email = i.User.Email
                    })
                    .ToListAsync();

                // Create view model
                var model = new AssignInstructorViewModel
                {
                    CourseId = course.Id,
                    CourseName = course.Name,
                    AvailableInstructors = instructors ?? new List<InstructorOption>()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignInstructor(AssignInstructorViewModel model)
        {
            // Reload instructors if validation fails
            if (!ModelState.IsValid)
            {
                model.AvailableInstructors = await _context.Instructors
                    .Include(i => i.User)
                    .Where(i => i.IsAvailable)
                    .Select(i => new InstructorOption
                    {
                        Id = i.Id,
                        Name = $"{i.User.FirstName} {i.User.LastName}",
                        Email = i.User.Email
                    })
                    .ToListAsync();

                var courseForName = await _context.Courses.FindAsync(model.CourseId);
                model.CourseName = courseForName?.Name ?? "Unknown";

                return View(model);
            }

            try
            {
                // Check if already assigned
                var exists = await _context.InstructorCourses
                    .AnyAsync(ic => ic.InstructorId == model.InstructorId &&
                                   ic.CourseId == model.CourseId);

                if (exists)
                {
                    TempData["Error"] = "This instructor is already assigned to this course.";
                    return RedirectToAction(nameof(Index));
                }

                // Create assignment
                var instructorCourse = new InstructorCourse
                {
                    InstructorId = model.InstructorId,
                    CourseId = model.CourseId,
                    AssignedDate = DateTime.Now,
                    IsActive = true
                };

                await _context.InstructorCourses.AddAsync(instructorCourse);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Instructor assigned successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";

                // Reload data on error
                model.AvailableInstructors = await _context.Instructors
                    .Include(i => i.User)
                    .Where(i => i.IsAvailable)
                    .Select(i => new InstructorOption
                    {
                        Id = i.Id,
                        Name = $"{i.User.FirstName} {i.User.LastName}",
                        Email = i.User.Email
                    })
                    .ToListAsync();

                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> RemoveInstructor(int courseId, int instructorId)
        {
            try
            {
                var instructorCourse = await _context.InstructorCourses
                    .FirstOrDefaultAsync(ic => ic.CourseId == courseId && ic.InstructorId == instructorId);

                if (instructorCourse != null)
                {
                    _context.InstructorCourses.Remove(instructorCourse);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true });
                }

                return Json(new { success = false });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}