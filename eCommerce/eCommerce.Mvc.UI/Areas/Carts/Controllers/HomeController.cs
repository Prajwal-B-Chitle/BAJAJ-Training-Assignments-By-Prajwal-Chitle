using eCommerce.Application.Contracts;
using eCommerce.Application.Service;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;
using eCommerce.Mvc.UI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Carts.Controllers;

[Area("Carts")]
public class HomeController : Controller
{
    private readonly CartsService _cartsService;
    private readonly CartItemsService _cartItemsService;
    private readonly CommonQueriesService _commonQueriesService;
    private readonly ProductsService _productsService;
    private readonly OrdersService _ordersService;
    private readonly IMemoryCache _memoryCache;
    private readonly IConfiguration _configuration;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRazorpayService _razorpayService;

    public HomeController(
        CartsService cartsService,
        CartItemsService cartItemsService,
        CommonQueriesService commonQueriesService,
        ProductsService productsService,
        OrdersService ordersService,
        IMemoryCache memoryCache,
        IConfiguration configuration,
        UserManager<ApplicationUser> userManager,
        IRazorpayService razorpayService)
    {
        _cartsService = cartsService;
        _cartItemsService = cartItemsService;
        _commonQueriesService = commonQueriesService;
        _productsService = productsService;
        _ordersService = ordersService;
        _memoryCache = memoryCache;
        _configuration = configuration;
        _userManager = userManager;
        _razorpayService = razorpayService;
    }

    private async Task<IEnumerable<Product>> GetCachedProductsAsync()
    {
        if (!_memoryCache.TryGetValue("ProductsCache", out IEnumerable<Product>? products) || products == null)
        {
            products = await _productsService.GetAllProductsAsync();
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(45),
                SlidingExpiration = TimeSpan.FromMinutes(5)
            };
            _memoryCache.Set("ProductsCache", products, options);
        }
        return products ?? new List<Product>();
    }

    public async Task<IActionResult> YourCart()
    {
        int cartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));
        var myCartItems = cartId > 0
            ? await _commonQueriesService.GetYourCartItemsAsync(cartId)
            : new List<YourCartVm>();

        var allProducts = await GetCachedProductsAsync();
        var inCartProductIds = myCartItems.Select(ci => ci.ProductId).ToHashSet();
        ViewBag.Suggestions = allProducts
            .Where(p => !inCartProductIds.Contains(p.ProductId))
            .Take(4)
            .ToList();

        if (ViewBag.Suggestions == null || ((List<Product>)ViewBag.Suggestions).Count == 0)
        {
            ViewBag.Suggestions = allProducts.Take(4).ToList();
        }

        return View(myCartItems);
    }

    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, int size = 7)
    {
        if (quantity < 1) quantity = 1;
        if (quantity > 10) quantity = 10;

        if (HttpContext.Session.GetInt32("CartId") == null)
        {
            Cart cart = new Cart()
            {
                CartDate = DateTime.Now,
                CustomerId = 1
            };
            await _cartsService.CreateNewCart(cart);
            HttpContext.Session.SetInt32("CartId", cart.CartId);
        }

        int cartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));

        var existingItems = await _cartItemsService.GetCartItemsByCartId(cartId);
        var existingItem = existingItems.FirstOrDefault(ci => ci.ProductId == productId && ci.Size == size);

        if (existingItem != null)
        {
            int newQty = Math.Min(existingItem.Quantity + quantity, 10);
            await _cartItemsService.UpdateCartItemQuantity(existingItem.CartItemId, newQty);
        }
        else
        {
            CartItem cartItem = new CartItem()
            {
                CartId = cartId,
                ProductId = productId,
                Quantity = quantity,
                Size = size
            };
            await _cartItemsService.AddNewCartItem(cartItem);
        }

        return RedirectToAction("YourCart");
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        if (quantity < 1) quantity = 1;
        if (quantity > 10) quantity = 10;

        await _cartItemsService.UpdateCartItemQuantity(cartItemId, quantity);

        int cartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));
        var items = await _commonQueriesService.GetYourCartItemsAsync(cartId);

        var updatedItem = items.FirstOrDefault(i => i.CartItemId == cartItemId);
        double subTotal = items.Sum(i => i.Price * i.Quantity);
        double grandTotal = items.Sum(i => i.TotalPrice);
        double discount = subTotal - grandTotal;

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.Headers.Accept.ToString().Contains("application/json"))
        {
            return Json(new
            {
                success = true,
                quantity = quantity,
                itemTotal = updatedItem != null ? updatedItem.TotalPrice.ToString("N2") : "0.00",
                subTotal = subTotal.ToString("N2"),
                discount = discount.ToString("N2"),
                grandTotal = grandTotal.ToString("N2"),
                itemCount = items.Sum(i => i.Quantity)
            });
        }

        return RedirectToAction("YourCart");
    }

    [HttpPost]
    [HttpGet]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        await _cartItemsService.RemoveCartItem(cartItemId);

        int cartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));
        var items = await _commonQueriesService.GetYourCartItemsAsync(cartId);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.Headers.Accept.ToString().Contains("application/json"))
        {
            double subTotal = items.Sum(i => i.Price * i.Quantity);
            double grandTotal = items.Sum(i => i.TotalPrice);
            double discount = subTotal - grandTotal;

            return Json(new
            {
                success = true,
                remainingItems = items.Count,
                subTotal = subTotal.ToString("N2"),
                discount = discount.ToString("N2"),
                grandTotal = grandTotal.ToString("N2"),
                itemCount = items.Sum(i => i.Quantity)
            });
        }

        return RedirectToAction("YourCart");
    }

    [HttpPost]
    [HttpGet]
    public async Task<IActionResult> EmptyCart()
    {
        int cartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));
        if (cartId > 0)
        {
            await _cartItemsService.EmptyCart(cartId);
        }

        return RedirectToAction("YourCart");
    }

    // Must be logged in to buy/checkout
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        int cartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));
        var items = cartId > 0
            ? await _commonQueriesService.GetYourCartItemsAsync(cartId)
            : new List<YourCartVm>();

        if (!items.Any())
        {
            return RedirectToAction("YourCart");
        }

        var user = await _userManager.GetUserAsync(User);
        string userEmail = user?.Email ?? User.Identity?.Name ?? "";
        var existingCustomer = !string.IsNullOrEmpty(userEmail)
            ? await _ordersService.GetCustomerByEmailAsync(userEmail)
            : null;

        ViewBag.CartItems = items;
        ViewBag.SubTotal = items.Sum(i => i.Price * i.Quantity);
        ViewBag.GrandTotal = items.Sum(i => i.TotalPrice);
        ViewBag.TotalDiscount = (double)ViewBag.SubTotal - (double)ViewBag.GrandTotal;
        ViewBag.UserEmail = userEmail;

        var customerModel = existingCustomer ?? new Customer
        {
            Email = userEmail,
            ContactName = user?.UserName?.Split('@')[0] ?? ""
        };

        return View(customerModel);
    }

    // Step 1 of online payment: create a Razorpay order on the server
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRazorpayOrder()
    {
        int cartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));
        var items = cartId > 0
            ? await _commonQueriesService.GetYourCartItemsAsync(cartId)
            : new List<YourCartVm>();

        if (!items.Any())
        {
            return BadRequest(new { error = "Cart is empty" });
        }

        decimal total = (decimal)items.Sum(i => i.TotalPrice);

        try
        {
            var result = await _razorpayService.CreateOrderAsync(
                total,
                "rcpt_" + Guid.NewGuid().ToString("N")[..12]);

            HttpContext.Session.SetString("RzpOrderId", result.OrderId);

            return Json(new
            {
                orderId = result.OrderId,
                amount = result.Amount,
                currency = result.Currency,
                key = _configuration["Razorpay:KeyId"]
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // Step 2: verify payment signature, then save the order
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(
        Customer customerInfo,
        string paymentMethod,
        string? razorpay_payment_id,
        string? razorpay_order_id,
        string? razorpay_signature)
    {
        int cartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));
        var items = cartId > 0
            ? await _commonQueriesService.GetYourCartItemsAsync(cartId)
            : new List<YourCartVm>();

        if (!items.Any())
        {
            return RedirectToAction("YourCart");
        }

        bool isCod = string.Equals(paymentMethod, "Cash on Delivery", StringComparison.OrdinalIgnoreCase);

        if (!isCod)
        {
            var expectedOrderId = HttpContext.Session.GetString("RzpOrderId");

            if (string.IsNullOrWhiteSpace(razorpay_order_id) ||
                razorpay_order_id != expectedOrderId ||
                string.IsNullOrWhiteSpace(razorpay_payment_id) ||
                string.IsNullOrWhiteSpace(razorpay_signature) ||
                !_razorpayService.VerifyPaymentSignature(
                    razorpay_order_id, razorpay_payment_id, razorpay_signature))
            {
                return RedirectToAction("Checkout");
            }

            HttpContext.Session.Remove("RzpOrderId");
        }

        var user = await _userManager.GetUserAsync(User);
        string loggedInEmail = user?.Email ?? User.Identity?.Name ?? customerInfo.Email;
        if (string.IsNullOrWhiteSpace(customerInfo.Email))
        {
            customerInfo.Email = loggedInEmail;
        }

        // Save or update real customer record in DB
        var savedCustomer = await _ordersService.SaveOrUpdateCustomerAsync(
            customerInfo.ContactName,
            customerInfo.Email,
            customerInfo.Phone,
            customerInfo.Address,
            customerInfo.City,
            customerInfo.Zipcode);

        double subTotal = items.Sum(i => i.Price * i.Quantity);
        double grandTotal = items.Sum(i => i.TotalPrice);
        double discount = subTotal - grandTotal;

        var order = new Order
        {
            OrderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Random.Shared.Next(1000, 9999),
            OrderDate = DateTime.Now,
            CustomerId = savedCustomer.CustomerId,
            UserEmail = loggedInEmail,
            CustomerName = savedCustomer.ContactName,
            CustomerPhone = savedCustomer.Phone,
            ShippingAddress = savedCustomer.Address,
            City = savedCustomer.City,
            Zipcode = savedCustomer.Zipcode,
            PaymentMethod = isCod ? "Cash on Delivery" : "Razorpay Online Payment",
            PaymentStatus = isCod ? "Pending (Cash on Delivery)" : "Paid",
            PaymentId = isCod
                ? "COD-" + Guid.NewGuid().ToString("N")[..8].ToUpper()
                : razorpay_payment_id!,
            SubTotal = subTotal,
            TotalDiscount = discount,
            GrandTotal = grandTotal
        };

        var orderItems = items.Select(i => new OrderItem
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            CategoryName = i.CategoryName,
            Picture = i.Picture,
            Size = i.Size,
            Quantity = i.Quantity,
            UnitPrice = i.Price,
            Discount = i.Discount,
            TotalPrice = i.TotalPrice
        }).ToList();

        int orderId = await _ordersService.CreateOrderAsync(order, orderItems);

        // Empty cart in DB after order is saved
        if (cartId > 0)
        {
            await _cartItemsService.EmptyCart(cartId);
        }

        return RedirectToAction("Invoice", new { orderId });
    }

    [Authorize]
    public async Task<IActionResult> Invoice(int orderId)
    {
        var order = await _ordersService.GetOrderWithItemsAsync(orderId);
        if (order == null)
        {
            return RedirectToAction("MyOrders");
        }

        var user = await _userManager.GetUserAsync(User);
        string loggedInEmail = user?.Email ?? User.Identity?.Name ?? "";
        if (!order.UserEmail.Equals(loggedInEmail, StringComparison.OrdinalIgnoreCase))
        {
            return Forbid();
        }

        return View(order);
    }

    [Authorize]
    public async Task<IActionResult> MyOrders()
    {
        var user = await _userManager.GetUserAsync(User);
        string loggedInEmail = user?.Email ?? User.Identity?.Name ?? "";
        var orders = await _ordersService.GetOrdersByUserEmailAsync(loggedInEmail);
        return View(orders);
    }
}