//using CenterConnect.Models.Entities;

//namespace CenterConnect.Models.ViewModels
//{
//    // Admin Dashboard ViewModel
//    public class AdminDashboardViewModel
//    {
//        public int TotalStudents { get; set; }
//        public int TotalInstructors { get; set; }
//        public int TotalCourses { get; set; }
//        public int TotalMeetings { get; set; }
//        public decimal StudentsGrowth { get; set; }
//        public int ActiveCourses { get; set; }
//        public int ScheduledMeetings { get; set; }
//        public List<ActivityViewModel> RecentActivities { get; set; }
//        public List<Meeting> UpcomingMeetings { get; set; }
//    }

//    // Instructor Dashboard ViewModel
//    public class InstructorDashboardViewModel
//    {
//        public int InstructorId { get; set; }
//        public string InstructorName { get; set; }
//        public int TotalCourses { get; set; }
//        public int TotalStudents { get; set; }
//        public int UpcomingMeetingsCount { get; set; }
//        public int TodayMeetings { get; set; }
//        public List<Meeting> UpcomingMeetings { get; set; }
//        public List<ActivityViewModel> RecentActivities { get; set; }
//        public List<Course> MyCourses { get; set; }
//    }

//    // Student Dashboard ViewModel
//    public class StudentDashboardViewModel
//    {
//        public int StudentId { get; set; }
//        public string StudentName { get; set; }
//        public int EnrolledCourses { get; set; }
//        public int ScheduledMeetings { get; set; }
//        public int TodayMeetings { get; set; }
//        public int TotalInstructors { get; set; }
//        public List<Meeting> UpcomingMeetings { get; set; }
//        public List<Course> MyCourses { get; set; }
//        public List<ActivityViewModel> RecentActivities { get; set; }
//    }

//    // Activity Item ViewModel
//    public class ActivityViewModel
//    {
//        public string Icon { get; set; }
//        public string IconColor { get; set; }
//        public string Title { get; set; }
//        public string TimeAgo { get; set; }
//    }
//}