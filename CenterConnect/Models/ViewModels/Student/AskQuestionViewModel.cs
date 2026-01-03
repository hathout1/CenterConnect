using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.ViewModels.Student
{
    public class AskQuestionViewModel
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please select an instructor")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid instructor")]
        public int InstructorId { get; set; }

        [Required(ErrorMessage = "Please select a course")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid course")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Please enter your question")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Question must be between 10 and 1000 characters")]
        public string QuestionText { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5")]
        public int Priority { get; set; } = 3;

        // For dropdowns
        public List<InstructorOption> AvailableInstructors { get; set; } = new();
        public List<CourseOption> AvailableCourses { get; set; } = new();
    }
}
