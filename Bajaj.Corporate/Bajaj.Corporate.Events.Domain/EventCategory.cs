using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class EventCategory
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Organization Id is required")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [MaxLength(100, ErrorMessage = "Category Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [MaxLength(7, ErrorMessage = "Color Code cannot exceed 7 characters")]
        public string? ColorCode { get; set; }

        [MaxLength(50, ErrorMessage = "Icon cannot exceed 50 characters")]
        public string? Icon { get; set; }

        // Navigation Properties
        public Organization? Organization { get; set; }

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}