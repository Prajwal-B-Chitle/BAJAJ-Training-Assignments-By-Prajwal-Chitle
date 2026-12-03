
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        // Foreign Key

        [Required(ErrorMessage = "Order is required.")]
        public int OrderId { get; set; }

        // Invoice Properties

        [Required(ErrorMessage = "Invoice date is required.")]
        public DateTime InvoiceDate { get; set; }

        [Required(ErrorMessage = "Due date is required.")]
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "Invoice amount is required.")]
        [Range(0.01, 10000000,
            ErrorMessage = "Invoice amount must be greater than zero.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment status is required.")]
        [StringLength(20,
            ErrorMessage = "Payment status cannot exceed 20 characters.")]
        public string PaymentStatus { get; set; }

        // Navigation Property

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }
    }
}
