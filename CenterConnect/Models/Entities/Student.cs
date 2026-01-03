// Models/Student.cs
using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.Entities
{
    public class Student : BaseEntity
    {
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string StudentNumber { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Question> Questions { get; set; }
        public ICollection<Meeting> Meetings { get; set; }
    }
}