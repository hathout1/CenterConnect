using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.ViewModels.Admin
{

    public class CreateInstructorViewModel
    {
        public int Id { get; set; } // For Edit

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string Bio { get; set; }

        public string Expertise { get; set; }

        public string Education { get; set; }

        [Range(0, 50, ErrorMessage = "Years of experience must be between 0 and 50")]
        public int YearsOfExperience { get; set; }

        // IMPORTANT: NO [Required] attribute - it's optional!
        public IFormFile? ProfilePicture { get; set; }

        // For Edit view to show current picture
        public string CurrentProfilePictureUrl { get; set; }
    }
}
