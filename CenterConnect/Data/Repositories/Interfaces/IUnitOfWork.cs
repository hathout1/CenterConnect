using CenterConnect.Models.Entities;

namespace CenterConnect.Data.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ApplicationDbContext GetContext();
        IRepository<Student> Students { get; }
        IRepository<Instructor> Instructors { get; }
        IRepository<Course> Courses { get; }
        IRepository<Department> Department { get; }
        IRepository<Enrollment> Enrollments { get; }
        IRepository<InstructorCourse> InstructorCourses { get; }
        IRepository<Question> Questions { get; }
        IRepository<Meeting> Meetings { get; }
        IRepository<InstructorAvailability> InstructorAvailabilities { get; }
        IRepository<EmailLog> EmailLogs { get; }
        Task<int> SaveAsync();
        int Save();
    }
}
