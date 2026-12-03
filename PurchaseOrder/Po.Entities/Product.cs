
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Product name must be between 3 and 100 characters.")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Product price is required.")]
        [Range(0.01, 1000000,
            ErrorMessage = "Product price must be between 0.01 and 1000000.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stock quantity is required.")]
        [Range(0, 100000,
            ErrorMessage = "Stock quantity must be between 0 and 100000.")]
        public int StockQuantity { get; set; }

        // Foreign Keys
        [Required(ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please select a supplier.")]
        public int SupplierId { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public Supplier Supplier { get; set; }
    }
}
