using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class Venue
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Organization Id is required")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Venue Name is required")]
        [MaxLength(150, ErrorMessage = "Venue Name cannot exceed 150 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location Type is required")]
        [MaxLength(20, ErrorMessage = "Location Type cannot exceed 20 characters")]
        public string LocationType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address or Link is required")]
        [MaxLength(255, ErrorMessage = "Address or Link cannot exceed 255 characters")]
        public string AddressOrLink { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Maximum Capacity must be greater than 0")]
        public int? MaxCapacity { get; set; }

        // Navigation Properties
        public Organization? Organization { get; set; }

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}