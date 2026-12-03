using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Service;

public class OrdersService
{
    private readonly ICommonRepository<Order> _orderRepository;
    private readonly ICommonRepository<OrderItem> _orderItemRepository;
    private readonly ICommonRepository<Customer> _customerRepository;

    public OrdersService(
        ICommonRepository<Order> orderRepository,
        ICommonRepository<OrderItem> orderItemRepository,
        ICommonRepository<Customer> customerRepository)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _customerRepository = customerRepository;
    }

    public async Task<Customer?> GetCustomerByEmailAsync(string email)
    {
        var customers = await _customerRepository.GetAllAsync();
        return customers.FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<Customer> SaveOrUpdateCustomerAsync(string name, string email, string phone, string address, string city, int zipcode)
    {
        var existing = await GetCustomerByEmailAsync(email);
        if (existing != null)
        {
            existing.ContactName = name;
            existing.Phone = phone;
            existing.Address = address;
            existing.City = city;
            existing.Zipcode = zipcode;
            await _customerRepository.UpdateAsync(existing);
            return existing;
        }

        var customer = new Customer
        {
            ContactName = name,
            Email = email,
            Phone = phone,
            Address = address,
            City = city,
            Zipcode = zipcode
        };
        await _customerRepository.AddAsync(customer);
        return customer;
    }

    public async Task<int> CreateOrderAsync(Order order, List<OrderItem> items)
    {
        await _orderRepository.AddAsync(order);
        foreach (var item in items)
        {
            item.OrderId = order.OrderId;
            await _orderItemRepository.AddAsync(item);
        }
        return order.OrderId;
    }

    public async Task<Order?> GetOrderWithItemsAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null) return null;

        var allItems = await _orderItemRepository.GetAllAsync();
        order.OrderItems = allItems.Where(i => i.OrderId == orderId).ToList();
        return order;
    }

    public async Task<List<Order>> GetOrdersByUserEmailAsync(string userEmail)
    {
        var orders = (await _orderRepository.GetAllAsync())
            .Where(o => o.UserEmail.Equals(userEmail, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        var allItems = await _orderItemRepository.GetAllAsync();
        foreach (var order in orders)
        {
            order.OrderItems = allItems.Where(i => i.OrderId == order.OrderId).ToList();
        }
        return orders;
    }
}
