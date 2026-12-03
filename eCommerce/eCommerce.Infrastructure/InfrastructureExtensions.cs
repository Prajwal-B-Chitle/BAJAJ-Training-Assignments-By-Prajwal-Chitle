
using eCommerce.Application.Contracts;
using eCommerce.Domain;

using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureRegistrations(
        this IServiceCollection services)
    {
        services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
        services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        services.AddScoped<ICommonRepository<Cart>, CommonRepository<Cart>>();
        services.AddScoped<ICommonRepository<CartItem>, CommonRepository<CartItem>>();
        services.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();
        services.AddScoped<ICommonRepository<Order>, CommonRepository<Order>>();
        services.AddScoped<ICommonRepository<OrderItem>, CommonRepository<OrderItem>>();

        services.AddScoped<ICommonQueriesRepository, CommonQueriesRepository>();

        return services;
    }

    public static IServiceCollection AddRazorpayRegistration(
        this IServiceCollection services,
        string keyId,
        string keySecret)
    {
        services.AddScoped<IRazorpayService>(
            _ => new RazorpayService(keyId, keySecret));

        return services;
    }
}
