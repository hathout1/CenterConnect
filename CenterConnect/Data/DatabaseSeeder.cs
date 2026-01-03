using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CenterConnect.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CenterConnect.Data
{
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DatabaseSeeder(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedAsync()
        {
            await SeedRolesAsync();

            // ⭐ ADD THIS - Only seeds admin if doesn't exist
            await SeedAdminAsync();

            await SeedDepartmentsAsync();
            await SeedInstructorsAsync();
            await SeedStudentsAsync();
            await SeedCoursesAsync();
            await SeedInstructorCoursesAsync();
            await SeedEnrollmentsAsync();
            await SeedInstructorAvailabilityAsync();
        }

        private async Task SeedRolesAsync()
        {
            var roles = new[] { "Admin", "Instructor", "Student" };

            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        // ⭐ NEW METHOD - Only creates admin if it doesn't exist
        private async Task SeedAdminAsync()
        {
            var adminEmail = "admin@centerconnect.com";
            var existingAdmin = await _userManager.FindByEmailAsync(adminEmail);

            if (existingAdmin == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(adminUser, "Admin123!");

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        private async Task SeedDepartmentsAsync()
        {
            if (_context.Departments.Any())
                return;

            var departments = new List<Department>
            {
                new Department { Name = "Computer Science", Code = "CS", Description = "Department of Computer Science and Engineering" },
                new Department { Name = "Mathematics", Code = "MATH", Description = "Department of Mathematics" },
                new Department { Name = "Physics", Code = "PHYS", Description = "Department of Physics" },
                new Department { Name = "Chemistry", Code = "CHEM", Description = "Department of Chemistry" },
                new Department { Name = "Biology", Code = "BIO", Description = "Department of Biology" }
            };

            _context.Departments.AddRange(departments);
            await _context.SaveChangesAsync();
        }

        private async Task SeedInstructorsAsync()
        {
            if (_context.Instructors.Any())
                return;

            var instructorUsers = new List<(ApplicationUser user, string password)>
            {
                (new ApplicationUser
                {
                    UserName = "instructor.john@centerconnect.com",
                    Email = "instructor.john@centerconnect.com",
                    FirstName = "John",
                    LastName = "Smith"
                }, "InstructorPass123!"),

                (new ApplicationUser
                {
                    UserName = "instructor.sarah@centerconnect.com",
                    Email = "instructor.sarah@centerconnect.com",
                    FirstName = "Sarah",
                    LastName = "Johnson"
                }, "InstructorPass123!")
            };

            var instructors = new List<Instructor>();

            foreach (var (user, password) in instructorUsers)
            {
                var existingUser = await _userManager.FindByEmailAsync(user.Email);
                if (existingUser != null)
                    continue;

                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Instructor");

                    instructors.Add(new Instructor
                    {
                        UserId = user.Id,
                        Bio = "Experienced instructor in computer science",
                        Expertise = "Software Development, Web Technologies, Database Design",
                        Education = "M.Sc. Computer Science",
                        YearsOfExperience = 5,
                        IsAvailable = true,
                        OfficeLocation = "Building A, Room 101",
                        PhoneNumber = "+1-555-0100",
                        ProfilePictureUrl = "/images/default-profile.jpg"
                    });
                }
            }

            if (instructors.Any())
            {
                _context.Instructors.AddRange(instructors);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedStudentsAsync()
        {
            if (_context.Students.Any())
                return;

            var studentUsers = new List<(ApplicationUser user, string password)>
            {
                (new ApplicationUser
                {
                    UserName = "student.alice@centerconnect.com",
                    Email = "student.alice@centerconnect.com",
                    FirstName = "Alice",
                    LastName = "Brown"
                }, "StudentPass123!"),

                (new ApplicationUser
                {
                    UserName = "student.bob@centerconnect.com",
                    Email = "student.bob@centerconnect.com",
                    FirstName = "Bob",
                    LastName = "Wilson"
                }, "StudentPass123!"),

                (new ApplicationUser
                {
                    UserName = "student.carol@centerconnect.com",
                    Email = "student.carol@centerconnect.com",
                    FirstName = "Carol",
                    LastName = "Davis"
                }, "StudentPass123!")
            };

            var students = new List<Student>();

            foreach (var (user, password) in studentUsers)
            {
                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Student");

                    students.Add(new Student
                    {
                        UserId = user.Id,
                        StudentNumber = $"STU{new Random().Next(10000, 99999)}",
                        EnrollmentDate = DateTime.Now,
                        IsActive = true
                    });
                }
            }

            _context.Students.AddRange(students);
            await _context.SaveChangesAsync();
        }

        private async Task SeedCoursesAsync()
        {
            if (_context.Courses.Any())
                return;

            var department = _context.Departments.First(d => d.Code == "CS");

            var courses = new List<Course>
            {
                new Course
                {
                    Code = "CS101",
                    Name = "Introduction to Programming",
                    Description = "Learn the basics of programming with C#",
                    Credits = 3,
                    DepartmentId = department.Id,
                    IsActive = true
                },
                new Course
                {
                    Code = "CS201",
                    Name = "Data Structures",
                    Description = "Study fundamental data structures and algorithms",
                    Credits = 4,
                    DepartmentId = department.Id,
                    IsActive = true
                },
                new Course
                {
                    Code = "CS301",
                    Name = "Web Development",
                    Description = "Build modern web applications with ASP.NET Core",
                    Credits = 3,
                    DepartmentId = department.Id,
                    IsActive = true
                }
            };

            _context.Courses.AddRange(courses);
            await _context.SaveChangesAsync();
        }

        private async Task SeedInstructorCoursesAsync()
        {
            if (_context.InstructorCourses.Any())
                return;

            var instructors = _context.Instructors.ToList();
            if (!instructors.Any())
                return;

            var courses = _context.Courses.ToList();

            var instructorCourses = new List<InstructorCourse>();
            foreach (var instructor in instructors)
            {
                foreach (var course in courses)
                {
                    instructorCourses.Add(new InstructorCourse
                    {
                        InstructorId = instructor.Id,
                        CourseId = course.Id,
                        AssignedDate = DateTime.Now,
                        IsActive = true
                    });
                }
            }

            _context.InstructorCourses.AddRange(instructorCourses);
            await _context.SaveChangesAsync();
        }

        private async Task SeedEnrollmentsAsync()
        {
            if (_context.Enrollments.Any())
                return;

            var students = _context.Students.ToList();
            var courses = _context.Courses.ToList();

            var enrollments = new List<Enrollment>();

            foreach (var student in students)
            {
                foreach (var course in courses.Take(2))
                {
                    enrollments.Add(new Enrollment
                    {
                        StudentId = student.Id,
                        CourseId = course.Id,
                        EnrollmentDate = DateTime.UtcNow
                    });
                }
            }

            _context.Enrollments.AddRange(enrollments);
            await _context.SaveChangesAsync();
        }

        private async Task SeedInstructorAvailabilityAsync()
        {
            if (_context.InstructorAvailabilities.Any())
                return;

            var instructors = _context.Instructors.ToList();
            if (!instructors.Any())
                return;

            var availabilities = new List<InstructorAvailability>();

            foreach (var instructor in instructors)
            {
                availabilities.AddRange(new[]
                {
                    new InstructorAvailability
                    {
                        InstructorId = instructor.Id,
                        DayOfWeek = DayOfWeek.Monday,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(12, 0, 0)
                    },
                    new InstructorAvailability
                    {
                        InstructorId = instructor.Id,
                        DayOfWeek = DayOfWeek.Wednesday,
                        StartTime = new TimeSpan(14, 0, 0),
                        EndTime = new TimeSpan(17, 0, 0)
                    },
                    new InstructorAvailability
                    {
                        InstructorId = instructor.Id,
                        DayOfWeek = DayOfWeek.Friday,
                        StartTime = new TimeSpan(10, 0, 0),
                        EndTime = new TimeSpan(12, 0, 0)
                    }
                });
            }

            _context.InstructorAvailabilities.AddRange(availabilities);
            await _context.SaveChangesAsync();
        }
    }
}