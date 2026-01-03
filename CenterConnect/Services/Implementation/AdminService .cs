using CenterConnect.Data;
using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CenterConnect.Models.Entities;

namespace CenterConnect.Services.Implementation
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<AdminDashboardViewModel> GetDashboardDataAsync()
        {
            var totalStudents = await _context.Students.CountAsync();
            var totalInstructors = await _context.Instructors.CountAsync();
            var totalCourses = await _context.Courses.CountAsync();
            var totalDepartments = await _context.Departments.CountAsync();
            var activeEnrollments = await _context.Enrollments.CountAsync(e => e.Status == "Active");
            var pendingQuestions = await _context.Questions.CountAsync(q => q.Status == "Pending");
            var upcomingMeetings = await _context.Meetings.CountAsync(m => m.Status == "Scheduled" && m.ScheduledDate > DateTime.Now);

            return new AdminDashboardViewModel
            {
                TotalStudents = totalStudents,
                TotalInstructors = totalInstructors,
                TotalCourses = totalCourses,
                TotalDepartments = totalDepartments,
                ActiveEnrollments = activeEnrollments,
                PendingQuestions = pendingQuestions,
                TotalEnrollments = activeEnrollments,
                UpcomingMeetings = upcomingMeetings
            };
        }

        public async Task<List<UserManagementViewModel>> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            var userList = new List<UserManagementViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var rolesString = string.Join(", ", roles);

                userList.Add(new UserManagementViewModel
                {
                    Id = user.Id,
                    UserId = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    FulltName = user.FullName,
                    Roles = rolesString,
                    Role = rolesString,
                    IsActive = user.IsActive,
                    CreatedDate = user.CreatedDate
                });
            }

            return userList;
        }

        public async Task<bool> DeleteUserAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return false;

                var result = await _userManager.DeleteAsync(user);
                return result.Succeeded;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ToggleUserStatusAsync(string userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}