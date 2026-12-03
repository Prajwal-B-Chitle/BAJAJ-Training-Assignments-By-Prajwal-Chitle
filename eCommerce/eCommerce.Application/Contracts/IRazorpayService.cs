
namespace eCommerce.Application.Contracts;

public interface IRazorpayService
{
    Task<RazorpayOrderResult> CreateOrderAsync(
        decimal amount,
        string receipt);

    bool VerifyPaymentSignature(
        string razorpayOrderId,
        string razorpayPaymentId,
        string razorpaySignature);
}

public sealed record RazorpayOrderResult(
    string OrderId,
    int Amount,
    string Currency);
