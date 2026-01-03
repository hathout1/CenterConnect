namespace CenterConnect.Models.Entities
{
    public class Question : BaseEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public string QuestionText { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Scheduled, Completed, Cancelled
        public int Priority { get; set; } = 3; // 1 (Low) to 5 (High)

        public DateTime SubmittedDate { get; set; } = DateTime.Now;
        public DateTime? ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        // Navigation property
        public Meeting Meeting { get; set; }
        public virtual ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();

    }
}
