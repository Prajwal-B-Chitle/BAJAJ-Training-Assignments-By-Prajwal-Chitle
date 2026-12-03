
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Shipper
    {
        [Key]
        public int ShipperId { get; set; }

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Company name must be between 3 and 100 characters.")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string Phone { get; set; }

        // Navigation Property
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
