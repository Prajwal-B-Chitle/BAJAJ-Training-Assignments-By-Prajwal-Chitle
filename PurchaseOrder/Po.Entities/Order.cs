
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Order date is required.")]
        public DateTime OrderDate { get; set; }

        [Required(ErrorMessage = "Required delivery date is required.")]
        public DateTime RequiredDate { get; set; }

        public DateTime? ShippedDate { get; set; }

        [Required(ErrorMessage = "Total amount is required.")]
        [Range(0.01, 10000000,
            ErrorMessage = "Total amount must be greater than zero.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // Foreign Keys

        [Required(ErrorMessage = "Customer is required.")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Employee is required.")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Shipper is required.")]
        public int ShipperId { get; set; }

        // Navigation Properties

        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }

        [ForeignKey(nameof(ShipperId))]
        public Shipper Shipper { get; set; }

        public ICollection<OrderDetails> OrderDetails { get; set; }
            = new List<OrderDetails>();

        public Invoice Invoice { get; set; }
    }
}
