using CenterConnect.Models.Entities;
using CenterConnect.Models.ViewModels.Instructor;

namespace CenterConnect.Data.Repositories.Interfaces
{
    public interface IInstructorService
    {
        Task<InstructorDashboardViewModel> GetDashboardDataAsync(string userId);
        Task<Instructor> GetInstructorByUserIdAsync(string userId);
        Task<bool> UpdateProfileAsync(InstructorProfileViewModel model);
        Task<List<QuestionQueueViewModel>> GetQuestionQueueAsync(int instructorId);
        Task<bool> ScheduleMeetingAsync(ScheduleMeetingViewModel model);
        Task<List<AvailabilityViewModel>> GetAvailabilityAsync(int instructorId);
        Task<bool> UpdateAvailabilityAsync(List<AvailabilityViewModel> availabilities, int instructorId);
        Task<IEnumerable<MyCourseViewModel>> GetInstructorCoursesAsync(int instructorId);
    }
}
