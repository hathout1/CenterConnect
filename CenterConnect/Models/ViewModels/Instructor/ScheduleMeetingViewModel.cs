using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.ViewModels.Instructor
{
    public class ScheduleMeetingViewModel
    {
        public int QuestionId { get; set; }
        public int InstructorId { get; set; }
        public int StudentId { get; set; }

        // These are for display only - NOT required for submission
        public string? StudentName { get; set; }
        public string? QuestionText { get; set; }

        [Required(ErrorMessage = "Please select a date and time")]
        [Display(Name = "Meeting Date & Time")]
        public DateTime ScheduledDate { get; set; }

        [Required]
        [Range(15, 180, ErrorMessage = "Duration must be between 15 and 180 minutes")]
        [Display(Name = "Duration (minutes)")]
        public int Duration { get; set; } = 30;

        // Optional fields - NOT required
        [Display(Name = "Meeting Location")]
        public string? Location { get; set; }

        [Display(Name = "Online Meeting URL")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? MeetingUrl { get; set; }

        [Display(Name = "Notes")]
        public string? Notes { get; set; }
    }
}