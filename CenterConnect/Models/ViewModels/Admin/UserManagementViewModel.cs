namespace CenterConnect.Models.ViewModels.Admin
{
    public class UserManagementViewModel
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string FulltName { get; set; }
        public string Roles { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
