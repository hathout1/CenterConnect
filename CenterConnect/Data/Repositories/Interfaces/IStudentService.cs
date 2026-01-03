using CenterConnect.Models.Entities;
using CenterConnect.Models.ViewModels.Student;

namespace CenterConnect.Data.Repositories.Interfaces
{
    public interface IStudentService
    {
        Task<StudentDashboardViewModel> GetDashboardDataAsync(string userId);
        Task<Student> GetStudentByUserIdAsync(string userId);
        Task<List<EnrollmentViewModel>> GetAvailableCoursesAsync(int studentId);
        Task<bool> EnrollInCourseAsync(int studentId, int courseId);
        Task<List<InstructorListViewModel>> GetInstructorsAsync();
        Task<bool> AskQuestionAsync(AskQuestionViewModel model);
        Task<List<StudentMeetingViewModel>> GetMyMeetingsAsync(int studentId);
        Task<List<MyQuestionsViewModel>> GetMyQuestionsAsync(int studentId);
        Task<List<EnrollmentViewModel>> GetInstructorCoursesAsync(int instructorId, int studentId);
        Task<List<InstructorListViewModel>> GetEnrolledCoursesInstructorsAsync(int studentId);
        Task<List<EnrollmentViewModel>> GetStudentEnrolledCoursesWithInstructorAsync(int studentId, int instructorId);

    }
}
