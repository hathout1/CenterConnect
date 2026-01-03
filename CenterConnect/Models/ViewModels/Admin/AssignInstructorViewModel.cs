using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.ViewModels.Admin
{
    public class AssignInstructorViewModel
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select an instructor")]
        [Display(Name = "Select Instructor")]
        public int InstructorId { get; set; }

        // Initialize to empty list to avoid null reference
        public List<InstructorOption> AvailableInstructors { get; set; } = new List<InstructorOption>();
    }
}
