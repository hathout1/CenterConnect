using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Models.Entities;

namespace CenterConnect.Data.Repositories.Implementation
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private bool _disposed = false;

        // Repository instances
        private IRepository<Student> _students;
        private IRepository<Instructor> _instructors;
        private IRepository<Course> _courses;
        private IRepository<Department> _departments;
        private IRepository<Enrollment> _enrollments;
        private IRepository<InstructorCourse> _instructorCourses;
        private IRepository<Question> _questions;
        private IRepository<Meeting> _meetings;
        private IRepository<InstructorAvailability> _instructorAvailabilities;
        private IRepository<EmailLog> _emailLogs;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        // Properties with lazy initialization
        public IRepository<Student> Students => _students ??= new Repository<Student>(_context);
        public IRepository<Instructor> Instructors => _instructors ??= new Repository<Instructor>(_context);
        public IRepository<Course> Courses => _courses ??= new Repository<Course>(_context);
        public IRepository<Department> Department => _departments ??= new Repository<Department>(_context);
        public IRepository<Enrollment> Enrollments => _enrollments ??= new Repository<Enrollment>(_context);
        public IRepository<InstructorCourse> InstructorCourses => _instructorCourses ??= new Repository<InstructorCourse>(_context);
        public IRepository<Question> Questions => _questions ??= new Repository<Question>(_context);
        public IRepository<Meeting> Meetings => _meetings ??= new Repository<Meeting>(_context);
        public IRepository<InstructorAvailability> InstructorAvailabilities => _instructorAvailabilities ??= new Repository<InstructorAvailability>(_context);
        public IRepository<EmailLog> EmailLogs => _emailLogs ??= new Repository<EmailLog>(_context);

        public ApplicationDbContext GetContext() => _context;

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _context.Dispose();
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}