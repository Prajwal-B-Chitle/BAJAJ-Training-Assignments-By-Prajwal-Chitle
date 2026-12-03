
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class OrderDetails
    {
        [Key]
        public int OrderDetailsId { get; set; }

        // Foreign Keys

        [Required(ErrorMessage = "Order is required.")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Product is required.")]
        public int ProductId { get; set; }

        // Other Properties

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, 10000,
            ErrorMessage = "Quantity must be between 1 and 10000.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Unit price is required.")]
        [Range(0.01, 1000000,
            ErrorMessage = "Unit price must be greater than zero.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Range(0, 100,
            ErrorMessage = "Discount must be between 0 and 100 percent.")]
        public decimal Discount { get; set; }

        // Navigation Properties

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }
    }
}
