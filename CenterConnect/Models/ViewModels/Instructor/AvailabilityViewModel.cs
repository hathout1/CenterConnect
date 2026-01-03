using System.ComponentModel.DataAnnotations;

namespace CenterConnect.Models.ViewModels.Instructor
{
    public class AvailabilityViewModel
    {
        public int Id { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }
}
