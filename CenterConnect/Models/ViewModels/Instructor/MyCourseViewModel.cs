namespace CenterConnect.Models.ViewModels.Instructor
{
    public class MyCourseViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string Description { get; set; }
        public int EnrolledStudents { get; set; }
        public int PendingQuestions { get; set; }
        public int Credits { get; set; }
        public string DepartmentName { get; set; }
        public bool IsActive { get; set; }
    }
}
