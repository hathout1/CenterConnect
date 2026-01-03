namespace CenterConnect.Models.ViewModels.Student
{
    public class EnrollmentViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string Description { get; set; }
        public int Credits { get; set; }
        public string DepartmentName { get; set; }
        public int EnrolledStudents { get; set; }
        public bool IsEnrolled { get; set; }
    }
}
