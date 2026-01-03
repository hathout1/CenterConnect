using CenterConnect.Data;
using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.Entities;
using CenterConnect.Models.ViewModels.Instructor;
using Microsoft.EntityFrameworkCore;

namespace CenterConnect.Services.Implementation
{
    public class InstructorService : IInstructorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        // OPTION 1: Keep both but ensure they're the same instance
        public InstructorService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;

            // CRITICAL: Verify they're the same instance
            if (!ReferenceEquals(unitOfWork.GetContext(), context))
            {
                throw new InvalidOperationException("UnitOfWork and ApplicationDbContext must be the same instance!");
            }
        }

        public async Task<InstructorDashboardViewModel> GetDashboardDataAsync(string userId)
        {
            var instructor = await _context.Instructors
                .Include(i => i.User)
                .Include(i => i.InstructorCourses)
                .Include(i => i.Questions)
                .Include(i => i.Meetings)
                .FirstOrDefaultAsync(i => i.UserId == userId);

            if (instructor == null)
                return null;

            return new InstructorDashboardViewModel
            {
                InstructorName = instructor.User.FullName,
                TotalCourses = instructor.InstructorCourses?.Count(ic => ic.IsActive) ?? 0,
                PendingQuestions = instructor.Questions?.Count(q => q.Status == "Pending") ?? 0,
                UpcomingMeetings = instructor.Meetings?.Count(m => m.Status == "Scheduled" && m.ScheduledDate > DateTime.Now) ?? 0
            };
        }

        public async Task<Instructor> GetInstructorByUserIdAsync(string userId)
        {
            return await _context.Instructors
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.UserId == userId);
        }

        public async Task<bool> UpdateProfileAsync(InstructorProfileViewModel model)
        {
            try
            {
                Console.WriteLine("=".PadRight(50, '='));
                Console.WriteLine("UPDATE PROFILE ASYNC - START");
                Console.WriteLine("=".PadRight(50, '='));

                Console.WriteLine($"InstructorId: {model.InstructorId}");
                Console.WriteLine($"Bio: '{model.Bio}'");
                Console.WriteLine($"Expertise: '{model.Expertise}'");
                Console.WriteLine($"Education: '{model.Education}'");
                Console.WriteLine($"Years: {model.YearsOfExperience}");
                Console.WriteLine($"ProfilePictureUrl: '{model.ProfilePictureUrl}'");

                // Check connection string
                Console.WriteLine($"\nDatabase Connection: {_context.Database.GetConnectionString()}");

                // Find the instructor
                Console.WriteLine($"\nSearching for instructor with ID: {model.InstructorId}");
                var instructor = await _context.Instructors
                    .FirstOrDefaultAsync(i => i.Id == model.InstructorId);

                if (instructor == null)
                {
                    Console.WriteLine($"❌ INSTRUCTOR NOT FOUND!");
                    Console.WriteLine($"Checking all instructors in database:");
                    var allInstructors = await _context.Instructors.ToListAsync();
                    Console.WriteLine($"Total instructors in DB: {allInstructors.Count}");
                    foreach (var inst in allInstructors)
                    {
                        Console.WriteLine($"  - ID: {inst.Id}, UserId: {inst.UserId}");
                    }
                    return false;
                }

                Console.WriteLine($"\n✅ FOUND INSTRUCTOR");
                Console.WriteLine($"Current values in DB:");
                Console.WriteLine($"  Bio: '{instructor.Bio}'");
                Console.WriteLine($"  Expertise: '{instructor.Expertise}'");
                Console.WriteLine($"  Education: '{instructor.Education}'");
                Console.WriteLine($"  Years: {instructor.YearsOfExperience}");
                Console.WriteLine($"  ProfilePictureUrl: '{instructor.ProfilePictureUrl}'");

                // Update properties
                Console.WriteLine($"\nUpdating properties...");
                instructor.Bio = model.Bio;
                instructor.Expertise = model.Expertise;
                instructor.Education = model.Education;
                instructor.YearsOfExperience = model.YearsOfExperience.Value;
                instructor.ProfilePictureUrl = model.ProfilePictureUrl;

                Console.WriteLine($"New values assigned:");
                Console.WriteLine($"  Bio: '{instructor.Bio}'");
                Console.WriteLine($"  Expertise: '{instructor.Expertise}'");
                Console.WriteLine($"  Education: '{instructor.Education}'");
                Console.WriteLine($"  Years: {instructor.YearsOfExperience}");
                Console.WriteLine($"  ProfilePictureUrl: '{instructor.ProfilePictureUrl}'");

                // Check entity state
                var entityState = _context.Entry(instructor).State;
                Console.WriteLine($"\nEntity State BEFORE marking modified: {entityState}");

                // Explicitly mark as modified
                _context.Entry(instructor).State = EntityState.Modified;

                entityState = _context.Entry(instructor).State;
                Console.WriteLine($"Entity State AFTER marking modified: {entityState}");

                // Check for modified properties
                var modifiedProperties = _context.Entry(instructor)
                    .Properties
                    .Where(p => p.IsModified)
                    .Select(p => p.Metadata.Name)
                    .ToList();

                Console.WriteLine($"\nModified properties ({modifiedProperties.Count}):");
                foreach (var prop in modifiedProperties)
                {
                    Console.WriteLine($"  - {prop}");
                }

                // Save changes
                Console.WriteLine($"\nCalling SaveChangesAsync...");
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"✅ SaveChanges returned: {result} rows affected");

                if (result == 0)
                {
                    Console.WriteLine($"⚠️ WARNING: No rows affected! Changes not saved!");
                }

                // Verify by re-querying
                Console.WriteLine($"\nVerifying changes in database...");
                var verifyInstructor = await _context.Instructors
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.Id == model.InstructorId);

                if (verifyInstructor != null)
                {
                    Console.WriteLine($"Values in DB after save:");
                    Console.WriteLine($"  Bio: '{verifyInstructor.Bio}'");
                    Console.WriteLine($"  Expertise: '{verifyInstructor.Expertise}'");
                    Console.WriteLine($"  Education: '{verifyInstructor.Education}'");
                    Console.WriteLine($"  Years: {verifyInstructor.YearsOfExperience}");
                    Console.WriteLine($"  ProfilePictureUrl: '{verifyInstructor.ProfilePictureUrl}'");

                    // Compare
                    bool bioMatches = verifyInstructor.Bio == model.Bio;
                    bool expertiseMatches = verifyInstructor.Expertise == model.Expertise;
                    bool educationMatches = verifyInstructor.Education == model.Education;
                    bool yearsMatch = verifyInstructor.YearsOfExperience == model.YearsOfExperience;

                    Console.WriteLine($"\nVerification:");
                    Console.WriteLine($"  Bio matches: {bioMatches}");
                    Console.WriteLine($"  Expertise matches: {expertiseMatches}");
                    Console.WriteLine($"  Education matches: {educationMatches}");
                    Console.WriteLine($"  Years match: {yearsMatch}");

                    if (!bioMatches || !expertiseMatches || !educationMatches || !yearsMatch)
                    {
                        Console.WriteLine($"\n❌ VERIFICATION FAILED! Database values don't match!");
                    }
                    else
                    {
                        Console.WriteLine($"\n✅ VERIFICATION SUCCESS! All values saved correctly!");
                    }
                }

                Console.WriteLine("=".PadRight(50, '='));
                Console.WriteLine("UPDATE PROFILE ASYNC - END");
                Console.WriteLine("=".PadRight(50, '='));

                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ EXCEPTION OCCURRED!");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }

                return false;
            }
        }

        public async Task<List<QuestionQueueViewModel>> GetQuestionQueueAsync(int instructorId)
        {
            return await _context.Questions
                .Include(q => q.Student)
                    .ThenInclude(s => s.User)
                .Include(q => q.Course)
                .Where(q => q.InstructorId == instructorId && q.Status == "Pending")
                .OrderBy(q => q.Priority)
                .ThenByDescending(q => q.SubmittedDate)
                .Select(q => new QuestionQueueViewModel
                {
                    QuestionId = q.Id,
                    StudentId = q.StudentId,
                    StudentName = q.Student.User.FirstName + " " + q.Student.User.LastName,
                    CourseName = q.Course != null ? q.Course.Name : "N/A",
                    QuestionText = q.QuestionText,
                    Priority = q.Priority,
                    AskedDate = q.SubmittedDate,
                    Status = q.Status
                })
                .ToListAsync();
        }

        public async Task<bool> ScheduleMeetingAsync(ScheduleMeetingViewModel model)
        {
            try
            {
                var meeting = new Meeting
                {
                    QuestionId = model.QuestionId,
                    InstructorId = model.InstructorId,
                    StudentId = model.StudentId,
                    ScheduledDate = model.ScheduledDate,
                    DurationMinutes = model.Duration,
                    MeetingUrl = model.MeetingUrl ?? string.Empty,
                    Location = model.Location ?? string.Empty,
                    Notes = model.Notes ?? string.Empty,
                    Status = "Scheduled",
                    EmailSent = false
                };

                await _context.Meetings.AddAsync(meeting);

                var question = await _context.Questions.FindAsync(model.QuestionId);
                if (question != null)
                {
                    question.Status = "Scheduled";
                    question.ScheduledDate = model.ScheduledDate;
                }

                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error scheduling meeting: {ex.Message}");
                return false;
            }
        }

        public async Task<List<AvailabilityViewModel>> GetAvailabilityAsync(int instructorId)
        {
            var availabilities = await _context.InstructorAvailabilities
                .Where(a => a.InstructorId == instructorId)
                .ToListAsync();

            if (!availabilities.Any())
            {
                return Enumerable.Range(0, 7).Select(day => new AvailabilityViewModel
                {
                    DayOfWeek = day,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(17, 0, 0),
                    IsAvailable = false
                }).ToList();
            }

            return availabilities.Select(a => new AvailabilityViewModel
            {
                Id = a.Id,
                DayOfWeek = (int)a.DayOfWeek,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                IsAvailable = a.IsAvailable
            }).ToList();
        }

        public async Task<bool> UpdateAvailabilityAsync(List<AvailabilityViewModel> availabilities, int instructorId)
        {
            try
            {
                var existing = await _context.InstructorAvailabilities
                    .Where(a => a.InstructorId == instructorId)
                    .ToListAsync();

                _context.InstructorAvailabilities.RemoveRange(existing);

                var newAvailabilities = availabilities
                    .Where(a => a.IsAvailable)
                    .Select(a => new InstructorAvailability
                    {
                        InstructorId = instructorId,
                        DayOfWeek = (DayOfWeek)a.DayOfWeek,
                        StartTime = a.StartTime,
                        EndTime = a.EndTime,
                        IsAvailable = true
                    });

                await _context.InstructorAvailabilities.AddRangeAsync(newAvailabilities);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<MyCourseViewModel>> GetInstructorCoursesAsync(int instructorId)
        {
            return await _context.InstructorCourses
                .Include(ic => ic.Course)
                    .ThenInclude(c => c.Department)
                .Include(ic => ic.Course)
                    .ThenInclude(c => c.Enrollments)
                .Include(ic => ic.Course)
                    .ThenInclude(c => c.Questions)
                .Where(ic => ic.InstructorId == instructorId && ic.IsActive)
                .Select(ic => new MyCourseViewModel
                {
                    CourseId = ic.Course.Id,
                    CourseName = ic.Course.Name,
                    CourseCode = ic.Course.Code,
                    Description = ic.Course.Description,
                    Credits = ic.Course.Credits,
                    DepartmentName = ic.Course.Department.Name,
                    EnrolledStudents = ic.Course.Enrollments.Count,
                    PendingQuestions = ic.Course.Questions.Count(q => q.Status == "Pending"),
                    IsActive = ic.Course.IsActive
                })
                .ToListAsync();
        }
    }
}