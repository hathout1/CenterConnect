namespace CenterConnect.Models.ViewModels.Student
{
    public class CourseEnrollmentViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string Description { get; set; }
        public int Credits { get; set; }
        public string DepartmentName { get; set; }
        public bool IsEnrolled { get; set; }
        public List<string> InstructorNames { get; set; }
    }
}
