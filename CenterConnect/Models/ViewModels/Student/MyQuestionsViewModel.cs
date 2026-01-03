namespace CenterConnect.Models.ViewModels.Student
{
    public class MyQuestionsViewModel
    {
        public int QuestionId { get; set; }
        public string InstructorName { get; set; }
        public string CourseName { get; set; }
        public string QuestionText { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool HasMeeting { get; set; }
        public DateTime? MeetingDate { get; set; }

        // New properties for meeting details
        public string MeetingUrl { get; set; }
        public string MeetingNotes { get; set; }
        public int? MeetingDuration { get; set; }
        public string MeetingLocation { get; set; }

        // Helper property to check if meeting has expired
        public bool IsMeetingExpired => HasMeeting && MeetingDate.HasValue && MeetingDate.Value < DateTime.Now;
    }
}
