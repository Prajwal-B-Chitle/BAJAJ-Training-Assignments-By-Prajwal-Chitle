namespace eCommerce.Domain.ViewModels;

public class OrderInvoiceVm
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string PaymentId { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Razorpay";
    public string PaymentStatus { get; set; } = "Paid";
    public string CustomerName { get; set; } = "Prajwal (Customer)";
    public string CustomerEmail { get; set; } = "customer@solestride.com";
    public string CustomerPhone { get; set; } = "+91 98765 43210";
    public string ShippingAddress { get; set; } = "123, Fashion High Street, Bengaluru, Karnataka, 560001";
    public List<YourCartVm> Items { get; set; } = new();
    public double SubTotal { get; set; }
    public double TotalDiscount { get; set; }
    public double ShippingFee { get; set; } = 0.0;
    public double GrandTotal { get; set; }
}
