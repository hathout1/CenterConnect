using CenterConnect.Models.ViewModels.Admin;

namespace CenterConnect.Data.Repositories.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardViewModel> GetDashboardDataAsync();
        Task<List<UserManagementViewModel>> GetAllUsersAsync();
        Task<bool> DeleteUserAsync(string userId);
        Task<bool> ToggleUserStatusAsync(string userId);
    }
}
