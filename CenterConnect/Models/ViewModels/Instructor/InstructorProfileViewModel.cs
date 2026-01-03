using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.ViewModels.Instructor
{
    public class InstructorProfileViewModel
    {
        public int? InstructorId { get; set; }

        [Display(Name = "Biography")]
        public string? Bio { get; set; }

        [Display(Name = "Expertise")]
        public string? Expertise { get; set; }

        [Display(Name = "Education")]
        public string? Education { get; set; }

        [Display(Name = "Years of Experience")]
        [Range(0, 50)]
        public int? YearsOfExperience { get; set; }

        //[Display(Name = "Profile Picture URL")]
        public string? ProfilePictureUrl { get; set; }

        // ADD THIS PROPERTY
        //[Display(Name = "Upload Profile Picture")]
        public IFormFile ProfilePicture { get; set; }
    }



}
