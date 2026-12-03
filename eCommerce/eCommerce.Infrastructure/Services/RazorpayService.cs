
using eCommerce.Application.Contracts;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace eCommerce.Infrastructure;

public class RazorpayService : IRazorpayService
{
    private readonly string _keyId;
    private readonly string _keySecret;

    private static readonly HttpClient _httpClient = new();

    public RazorpayService(string keyId, string keySecret)
    {
        _keyId = keyId;
        _keySecret = keySecret;
    }

    public async Task<RazorpayOrderResult> CreateOrderAsync(
        decimal amount,
        string receipt)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(receipt))
            throw new ArgumentException("Receipt is required.");

        int amountInPaise = checked(
            (int)decimal.Round(
                amount * 100,
                0,
                MidpointRounding.AwayFromZero));

        if (amountInPaise < 100)
            throw new ArgumentException("Minimum payment amount is ₹1.");

        var requestData = new
        {
            amount = amountInPaise,
            currency = "INR",
            receipt = receipt
        };

        string json = JsonSerializer.Serialize(requestData);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.razorpay.com/v1/orders");

        string credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_keyId}:{_keySecret}"));

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);

        request.Content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.SendAsync(request);

        string responseContent =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Razorpay order creation failed: {responseContent}");
        }

        using JsonDocument document =
            JsonDocument.Parse(responseContent);

        JsonElement root = document.RootElement;

        string orderId = root.GetProperty("id").GetString()!;

        int returnedAmount = root.GetProperty("amount").GetInt32();

        string currency = root.GetProperty("currency").GetString()!;

        return new RazorpayOrderResult(
            orderId,
            returnedAmount,
            currency);
    }

    public bool VerifyPaymentSignature(
        string razorpayOrderId,
        string razorpayPaymentId,
        string razorpaySignature)
    {
        if (string.IsNullOrWhiteSpace(razorpayOrderId) ||
            string.IsNullOrWhiteSpace(razorpayPaymentId) ||
            string.IsNullOrWhiteSpace(razorpaySignature))
        {
            return false;
        }

        string payload =
            $"{razorpayOrderId}|{razorpayPaymentId}";

        byte[] secretBytes = Encoding.UTF8.GetBytes(_keySecret);
        byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(secretBytes);

        byte[] hash = hmac.ComputeHash(payloadBytes);

        string generatedSignature =
            Convert.ToHexString(hash).ToLowerInvariant();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(generatedSignature),
            Encoding.UTF8.GetBytes(razorpaySignature));
    }
}
