
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Company name must be between 3 and 100 characters.")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Contact name is required.")]
        [StringLength(100,
            ErrorMessage = "Contact name cannot exceed 100 characters.")]
        public string ContactName { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Supplier address is required.")]
        [StringLength(250,
            ErrorMessage = "Address cannot exceed 250 characters.")]
        public string Address { get; set; }

        // Navigation Property
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
