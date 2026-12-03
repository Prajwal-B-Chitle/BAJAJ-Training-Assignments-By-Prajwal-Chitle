using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Organization Id is required")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Category Id is required")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Venue Id is required")]
        public int VenueId { get; set; }

        [Required(ErrorMessage = "Organizer Id is required")]
        public int OrganizerId { get; set; }

        [Required(ErrorMessage = "Event Title is required")]
        [MaxLength(200, ErrorMessage = "Event Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string? Description { get; set; }

        [MaxLength(255, ErrorMessage = "Banner URL cannot exceed 255 characters")]
        public string? BannerUrl { get; set; }

        [Required(ErrorMessage = "Start Date and Time is required")]
        public DateTime StartDateTime { get; set; }

        [Required(ErrorMessage = "End Date and Time is required")]
        public DateTime EndDateTime { get; set; }

        public DateTime? RegistrationDeadline { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Maximum Attendees must be greater than 0")]
        public int? MaxAttendees { get; set; }

        [Required(ErrorMessage = "Event Status is required")]
        [MaxLength(20, ErrorMessage = "Event Status cannot exceed 20 characters")]
        public string Status { get; set; } = "Draft";

        public bool IsMandatory { get; set; } = false;

        // Navigation Properties
        public Organization? Organization { get; set; }

        public EventCategory? Category { get; set; }

        public Venue? Venue { get; set; }

        public Employee? Organizer { get; set; }

        public ICollection<EventSession> EventSessions { get; set; } = new List<EventSession>();

        public ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

        public ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();
    }
}