// Models/Instructor.cs
using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.Entities
{
    public class Instructor : BaseEntity
    {
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        // Profile Information
        public string Bio { get; set; } // Instructor biography
        public string Expertise { get; set; } // Areas of expertise (comma-separated or JSON)
        public string Education { get; set; } // Educational background
        public string ProfilePictureUrl { get; set; }
        public int YearsOfExperience { get; set; }
        public bool IsAvailable { get; set; } = true;

        // Contact
        public string OfficeLocation { get; set; }
        public string PhoneNumber { get; set; }

        // Navigation properties
        public ICollection<InstructorCourse> InstructorCourses { get; set; }
        public ICollection<Question> Questions { get; set; }
        public ICollection<Meeting> Meetings { get; set; }
        public ICollection<InstructorAvailability> Availability { get; set; }
    }
}