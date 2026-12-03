using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class OrderItem
{
    [Key]
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? Picture { get; set; }

    public int Size { get; set; }
    public int Quantity { get; set; }
    public double UnitPrice { get; set; }
    public int Discount { get; set; }
    public double TotalPrice { get; set; }
}
