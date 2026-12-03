using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Organization Id is required")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [MaxLength(100, ErrorMessage = "Department Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(20, ErrorMessage = "Department Code cannot exceed 20 characters")]
        public string? Code { get; set; }

        // Navigation Properties
        public Organization? Organization { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
