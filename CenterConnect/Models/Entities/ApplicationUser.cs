// Models/ApplicationUser.cs
using Microsoft.AspNetCore.Identity;

namespace CenterConnect.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Student Student { get; set; }
        public Instructor Instructor { get; set; }
    }
}