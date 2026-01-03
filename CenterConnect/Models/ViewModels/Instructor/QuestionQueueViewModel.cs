namespace CenterConnect.Models.ViewModels.Instructor
{
    public class QuestionQueueViewModel
    {
        public int QuestionId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public string QuestionText { get; set; }
        public int Priority { get; set; }
        public DateTime AskedDate { get; set; }
        public string Status { get; set; }
    }
}


