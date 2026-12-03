using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class EventRegistration
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event Id is required")]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Employee Id is required")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Registration Date is required")]
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Registration Status is required")]
        [MaxLength(20, ErrorMessage = "Registration Status cannot exceed 20 characters")]
        public string Status { get; set; } = "Registered";

        public DateTime? CheckInTime { get; set; }

        [MaxLength(255, ErrorMessage = "QR Code Token cannot exceed 255 characters")]
        public string? QrCodeToken { get; set; }

        // Navigation Properties
        public Event? Event { get; set; }

        public Employee? Employee { get; set; }
    }
}