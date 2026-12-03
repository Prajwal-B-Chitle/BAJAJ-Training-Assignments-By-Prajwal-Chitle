using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class EventSession
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event Id is required")]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Session Title is required")]
        [MaxLength(200, ErrorMessage = "Session Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string? Description { get; set; }

        [MaxLength(150, ErrorMessage = "Speaker Name cannot exceed 150 characters")]
        public string? SpeakerName { get; set; }

        [Required(ErrorMessage = "Session Start Time is required")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Session End Time is required")]
        public DateTime EndTime { get; set; }

        [MaxLength(100, ErrorMessage = "Room or Track cannot exceed 100 characters")]
        public string? RoomOrTrack { get; set; }

        // Navigation Property
        public Event? Event { get; set; }
    }
}