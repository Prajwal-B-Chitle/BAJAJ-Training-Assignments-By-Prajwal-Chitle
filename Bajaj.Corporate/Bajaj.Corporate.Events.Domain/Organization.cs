using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class Organization
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Organization Name is required")]
        [MaxLength(150, ErrorMessage = "Organization Name cannot exceed 150 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "Domain cannot exceed 100 characters")]
        public string? Domain { get; set; }

        [MaxLength(255, ErrorMessage = "Logo URL cannot exceed 255 characters")]
        public string? LogoUrl { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ICollection<Department> Departments { get; set; } = new List<Department>();

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

        public ICollection<EventCategory> EventCategories { get; set; } = new List<EventCategory>();

        public ICollection<Venue> Venues { get; set; } = new List<Venue>();

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}