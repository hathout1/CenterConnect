// Models/Course.cs
using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.Entities
{
    public class Course : BaseEntity
    {
        public string Name { get; set; }
        public string Code { get; set; } // e.g., CS101
        public string Description { get; set; }
        public int Credits { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<InstructorCourse> InstructorCourses { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Question> Questions { get; set; }
    }
}