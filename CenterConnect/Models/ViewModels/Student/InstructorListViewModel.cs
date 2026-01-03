namespace CenterConnect.Models.ViewModels.Student
{
    public class InstructorListViewModel
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Bio { get; set; }
        public string Expertise { get; set; }
        public string Education { get; set; }
        public int YearsOfExperience { get; set; }
        public bool IsAvailable { get; set; }
        public string ProfilePictureUrl { get; set; }
    }
}
