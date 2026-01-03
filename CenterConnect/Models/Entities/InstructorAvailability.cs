// Models/InstructorAvailability.cs
using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.Entities
{
    public class InstructorAvailability : BaseEntity
    {
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public DayOfWeek DayOfWeek { get; set; } // 0 = Sunday, 6 = Saturday
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; } = true;

        // For specific date overrides
        public DateTime? SpecificDate { get; set; }
    }
}

