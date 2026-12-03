using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.Now;

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public string UserEmail { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Zipcode { get; set; }

    public string PaymentMethod { get; set; } = string.Empty; // "Razorpay" or "Cash on Delivery"
    public string PaymentStatus { get; set; } = string.Empty; // "Paid" or "Pending (COD)"
    public string PaymentId { get; set; } = string.Empty;

    public double SubTotal { get; set; }
    public double TotalDiscount { get; set; }
    public double GrandTotal { get; set; }

    public ICollection<OrderItem>? OrderItems { get; set; }
}
