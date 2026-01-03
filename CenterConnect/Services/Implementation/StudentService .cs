using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.Entities;
using CenterConnect.Models.ViewModels.Student;
using Microsoft.EntityFrameworkCore;
using CenterConnect.Data;
using Microsoft.Extensions.Logging;

namespace CenterConnect.Services.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IUnitOfWork unitOfWork, ApplicationDbContext context, ILogger<StudentService> logger)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _logger = logger;
        }

        public async Task<StudentDashboardViewModel> GetDashboardDataAsync(string userId)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                .Include(s => s.Questions)
                .Include(s => s.Meetings)
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
                return null;

            return new StudentDashboardViewModel
            {
                StudentName = student.User.FullName,
                EnrolledCourses = student.Enrollments?.Count ?? 0,
                PendingQuestions = student.Questions?.Count(q => q.Status == "Pending") ?? 0,
                UpcomingMeetings = student.Meetings?.Count(m => m.Status == "Scheduled" && m.ScheduledDate > DateTime.Now) ?? 0
            };
        }

        public async Task<Student> GetStudentByUserIdAsync(string userId)
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<List<EnrollmentViewModel>> GetAvailableCoursesAsync(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            var enrolledCourseIds = student?.Enrollments?.Select(e => e.CourseId).ToList() ?? new List<int>();

            var courses = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Enrollments)
                .Where(c => c.IsActive)
                .Select(c => new EnrollmentViewModel
                {
                    CourseId = c.Id,
                    CourseName = c.Name,
                    CourseCode = c.Code,
                    Description = c.Description,
                    Credits = c.Credits,
                    DepartmentName = c.Department.Name,
                    EnrolledStudents = c.Enrollments.Count,
                    IsEnrolled = enrolledCourseIds.Contains(c.Id)
                })
                .ToListAsync();

            return courses;
        }

        public async Task<bool> EnrollInCourseAsync(int studentId, int courseId)
        {
            try
            {
                var exists = await _context.Enrollments
                    .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);

                if (exists)
                {
                    _logger.LogWarning($"Student {studentId} already enrolled in course {courseId}");
                    return false;
                }

                var enrollment = new Enrollment
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    EnrollmentDate = DateTime.Now,
                    Status = "Active"
                };

                // FIX: Use _context instead of _unitOfWork
                await _context.Enrollments.AddAsync(enrollment);
                var result = await _context.SaveChangesAsync();

                _logger.LogInformation($"Student {studentId} enrolled in course {courseId}. Result: {result}");
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error enrolling student {studentId} in course {courseId}");
                return false;
            }
        }

        public async Task<List<InstructorListViewModel>> GetInstructorsAsync()
        {
            return await _context.Instructors
                .Include(i => i.User)
                .Where(i => i.IsAvailable)
                .Select(i => new InstructorListViewModel
                {
                    InstructorId = i.Id,
                    Name = i.User.FirstName + " " + i.User.LastName,
                    Email = i.User.Email,
                    Bio = i.Bio,
                    Expertise = i.Expertise,
                    Education = i.Education,
                    YearsOfExperience = i.YearsOfExperience,
                    IsAvailable = i.IsAvailable,
                    ProfilePictureUrl = i.ProfilePictureUrl
                })
                .ToListAsync();
        }

        public async Task<bool> AskQuestionAsync(AskQuestionViewModel model)
        {
            try
            {
                _logger.LogInformation($"=== ASK QUESTION START ===");
                _logger.LogInformation($"StudentId: {model.StudentId}");
                _logger.LogInformation($"InstructorId: {model.InstructorId}");
                _logger.LogInformation($"CourseId: {model.CourseId}");
                _logger.LogInformation($"QuestionText: {model.QuestionText?.Substring(0, Math.Min(50, model.QuestionText?.Length ?? 0))}...");
                _logger.LogInformation($"Priority: {model.Priority}");

                // Validate all required fields
                if (model.StudentId <= 0)
                {
                    _logger.LogError("Invalid StudentId: {0}", model.StudentId);
                    return false;
                }

                if (model.InstructorId <= 0)
                {
                    _logger.LogError("Invalid InstructorId: {0}", model.InstructorId);
                    return false;
                }

                if (model.CourseId <= 0)
                {
                    _logger.LogError("Invalid CourseId: {0}", model.CourseId);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(model.QuestionText))
                {
                    _logger.LogError("Question text is empty");
                    return false;
                }

                // Check if related entities exist
                var studentExists = await _context.Students.AnyAsync(s => s.Id == model.StudentId);
                var instructorExists = await _context.Instructors.AnyAsync(i => i.Id == model.InstructorId);
                var courseExists = await _context.Courses.AnyAsync(c => c.Id == model.CourseId);

                _logger.LogInformation($"Student exists: {studentExists}, Instructor exists: {instructorExists}, Course exists: {courseExists}");

                if (!studentExists)
                {
                    _logger.LogError($"Student with ID {model.StudentId} not found");
                    return false;
                }

                if (!instructorExists)
                {
                    _logger.LogError($"Instructor with ID {model.InstructorId} not found");
                    return false;
                }

                if (!courseExists)
                {
                    _logger.LogError($"Course with ID {model.CourseId} not found");
                    return false;
                }

                var question = new Question
                {
                    StudentId = model.StudentId,
                    InstructorId = model.InstructorId,
                    CourseId = model.CourseId,
                    QuestionText = model.QuestionText.Trim(),
                    Priority = model.Priority,
                    Status = "Pending",
                    SubmittedDate = DateTime.Now
                };

                _logger.LogInformation("Adding question to database...");

                // FIX: Use _context instead of _unitOfWork
                await _context.Questions.AddAsync(question);

                _logger.LogInformation("Saving changes...");
                var result = await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ Save result: {result} rows affected");
                _logger.LogInformation($"=== ASK QUESTION END ===");

                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Error in AskQuestionAsync: {ex.Message}");
                _logger.LogError($"Stack trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }

                return false;
            }
        }

        public async Task<List<StudentMeetingViewModel>> GetMyMeetingsAsync(int studentId)
        {
            return await _context.Meetings
                .Include(m => m.Instructor)
                    .ThenInclude(i => i.User)
                .Where(m => m.StudentId == studentId)
                .OrderBy(m => m.ScheduledDate)
                .Select(m => new StudentMeetingViewModel
                {
                    MeetingId = m.Id,
                    InstructorName = m.Instructor.User.FirstName + " " + m.Instructor.User.LastName,
                    ScheduledDate = m.ScheduledDate,
                    Duration = m.DurationMinutes,
                    Status = m.Status,
                    MeetingUrl = m.MeetingUrl,
                    Location = m.Location,
                    Notes = m.Notes
                })
                .ToListAsync();
        }

        public async Task<List<MyQuestionsViewModel>> GetMyQuestionsAsync(int studentId)
        {
            return await _context.Questions
                .Include(q => q.Instructor)
                    .ThenInclude(i => i.User)
                .Include(q => q.Course)
                .Include(q => q.Meeting)
                .Where(q => q.StudentId == studentId)
                .OrderByDescending(q => q.SubmittedDate)
                .Select(q => new MyQuestionsViewModel
                {
                    QuestionId = q.Id,
                    InstructorName = q.Instructor.User.FirstName + " " + q.Instructor.User.LastName,
                    CourseName = q.Course.Name,
                    QuestionText = q.QuestionText,
                    Status = q.Status,
                    CreatedDate = q.SubmittedDate,
                    HasMeeting = q.Meeting != null,
                    MeetingDate = q.Meeting != null ? q.Meeting.ScheduledDate : (DateTime?)null,
                    MeetingUrl = q.Meeting != null ? q.Meeting.MeetingUrl : null,
                    MeetingNotes = q.Meeting != null ? q.Meeting.Notes : null,
                    MeetingDuration = q.Meeting != null ? q.Meeting.DurationMinutes : (int?)null,
                    MeetingLocation = q.Meeting != null ? q.Meeting.Location : null
                })
                .ToListAsync();
        }
        public async Task<List<EnrollmentViewModel>> GetInstructorCoursesAsync(int instructorId, int studentId)
        {
            try
            {
                // Get courses that:
                // 1. Are taught by the selected instructor
                // 2. The student is enrolled in
                // 3. Both course and enrollment are active

                var courses = await _context.InstructorCourses
                    .Include(ic => ic.Course)
                        .ThenInclude(c => c.Department)
                    .Include(ic => ic.Course)
                        .ThenInclude(c => c.Enrollments)
                    .Where(ic => ic.InstructorId == instructorId
                              && ic.IsActive
                              && ic.Course.IsActive
                              && ic.Course.Enrollments.Any(e => e.StudentId == studentId && e.Status == "Active"))
                    .Select(ic => new EnrollmentViewModel
                    {
                        CourseId = ic.Course.Id,
                        CourseName = ic.Course.Name,
                        CourseCode = ic.Course.Code,
                        Description = ic.Course.Description,
                        Credits = ic.Course.Credits,
                        DepartmentName = ic.Course.Department.Name,
                        EnrolledStudents = ic.Course.Enrollments.Count,
                        IsEnrolled = true // Always true since we filtered by enrollment
                    })
                    .Distinct()
                    .ToListAsync();

                _logger.LogInformation($"Found {courses.Count} enrolled courses for student {studentId} with instructor {instructorId}");

                return courses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting enrolled courses for instructor {instructorId} and student {studentId}");
                return new List<EnrollmentViewModel>();
            }
        }

        public async Task<List<InstructorListViewModel>> GetEnrolledCoursesInstructorsAsync(int studentId)
        {
            try
            {
                // Get instructors who teach courses this student is enrolled in
                var instructors = await _context.Enrollments
                    .Include(e => e.Course)
                        .ThenInclude(c => c.InstructorCourses)
                            .ThenInclude(ic => ic.Instructor)
                                .ThenInclude(i => i.User)
                    .Where(e => e.StudentId == studentId && e.Status == "Active")
                    .SelectMany(e => e.Course.InstructorCourses
                        .Where(ic => ic.IsActive)
                        .Select(ic => ic.Instructor))
                    .Distinct()
                    .Where(i => i.IsAvailable)
                    .Select(i => new InstructorListViewModel
                    {
                        InstructorId = i.Id,
                        Name = i.User.FirstName + " " + i.User.LastName,
                        Email = i.User.Email,
                        Bio = i.Bio,
                        Expertise = i.Expertise,
                        Education = i.Education,
                        YearsOfExperience = i.YearsOfExperience,
                        IsAvailable = i.IsAvailable,
                        ProfilePictureUrl = i.ProfilePictureUrl
                    })
                    .ToListAsync();

                _logger.LogInformation($"Found {instructors.Count} instructors for student {studentId}'s enrolled courses");

                return instructors;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting instructors for student {studentId}'s enrolled courses");
                return new List<InstructorListViewModel>();
            }
        }

        public async Task<List<EnrollmentViewModel>> GetStudentEnrolledCoursesWithInstructorAsync(int studentId, int instructorId)
        {
            try
            {
                // Get courses where:
                // 1. Student is enrolled
                // 2. Selected instructor teaches the course
                // 3. Both enrollment and instructor assignment are active

                var courses = await _context.Enrollments
                    .Include(e => e.Course)
                        .ThenInclude(c => c.Department)
                    .Include(e => e.Course)
                        .ThenInclude(c => c.InstructorCourses)
                    .Include(e => e.Course)
                        .ThenInclude(c => c.Enrollments)
                    .Where(e => e.StudentId == studentId
                             && e.Status == "Active"
                             && e.Course.IsActive
                             && e.Course.InstructorCourses.Any(ic => ic.InstructorId == instructorId && ic.IsActive))
                    .Select(e => new EnrollmentViewModel
                    {
                        CourseId = e.Course.Id,
                        CourseName = e.Course.Name,
                        CourseCode = e.Course.Code,
                        Description = e.Course.Description,
                        Credits = e.Course.Credits,
                        DepartmentName = e.Course.Department.Name,
                        EnrolledStudents = e.Course.Enrollments.Count,
                        IsEnrolled = true
                    })
                    .Distinct()
                    .ToListAsync();

                _logger.LogInformation($"Found {courses.Count} enrolled courses for student {studentId} with instructor {instructorId}");

                return courses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting enrolled courses for student {studentId} with instructor {instructorId}");
                return new List<EnrollmentViewModel>();
            }
        }
    }
}