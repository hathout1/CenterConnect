namespace CenterConnect.Models.ViewModels.Student
{
    public class StudentMeetingViewModel
    {
        public int MeetingId { get; set; }
        public string InstructorName { get; set; }
        public DateTime ScheduledDate { get; set; }
        public int Duration { get; set; }
        public string Status { get; set; }
        public string MeetingUrl { get; set; }
        public string Location { get; set; }
        public string Notes { get; set; }
    }
}
