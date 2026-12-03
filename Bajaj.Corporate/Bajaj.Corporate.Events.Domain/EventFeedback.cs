using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class EventFeedback
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event Id is required")]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Employee Id is required")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [MaxLength(2000, ErrorMessage = "Comments cannot exceed 2000 characters")]
        public string? Comments { get; set; }

        [Required]
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Event? Event { get; set; }

        public Employee? Employee { get; set; }
    }
}