using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain
{
    public class Employee
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "User Id is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Organization Id is required")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Department Id is required")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Employee Code is required")]
        [MaxLength(50, ErrorMessage = "Employee Code cannot exceed 50 characters")]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Name is required")]
        [MaxLength(150, ErrorMessage = "Full Name cannot exceed 150 characters")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Employee Role is required")]
        [MaxLength(50, ErrorMessage = "Role cannot exceed 50 characters")]
        public string Role { get; set; } = "Employee";

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public Organization? Organization { get; set; }

        public Department? Department { get; set; }
        public User? User { get; set; }

        public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();

        public ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

        public ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();
    }
}