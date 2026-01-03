namespace CenterConnect.Models.ViewModels.Instructor
{
    public class InstructorDashboardViewModel
    {
        public string InstructorName { get; set; }
        public int TotalCourses { get; set; }
        public int PendingQuestions { get; set; }
        public int UpcomingMeetings { get; set; }
    }
}
