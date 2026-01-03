// Models/Meeting.cs
using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.Entities
{
    public class Meeting : BaseEntity
    {
        public int QuestionId { get; set; }
        public Question Question { get; set; }

        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public DateTime ScheduledDate { get; set; }
        public int DurationMinutes { get; set; } = 30;
        public string MeetingUrl { get; set; } // For virtual meetings
        public string Location { get; set; } // For in-person meetings

        public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled, Rescheduled
        public bool EmailSent { get; set; } = false;
        public DateTime? EmailSentDate { get; set; }

        public string Notes { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}