namespace CenterConnect.Models.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalCourses { get; set; }
        public int TotalDepartments { get; set; }
        public int ActiveEnrollments { get; set; }
        public int PendingQuestions { get; set; }

        // ADD THESE TWO PROPERTIES:
        public int TotalEnrollments { get; set; }
        public int UpcomingMeetings { get; set; }
    }
}
