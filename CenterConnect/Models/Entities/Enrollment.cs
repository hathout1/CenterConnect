// Models/Enrollment.cs
using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.Entities
{
    public class Enrollment : BaseEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Active"; // Active, Completed, Dropped
        public decimal? Grade { get; set; }
    }
}