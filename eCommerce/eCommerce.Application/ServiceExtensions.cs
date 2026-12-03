using eCommerce.Application.Service;
using eCommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
    {

        services.AddScoped<CategoryService>();

        services.AddScoped<ProductsService>();

        services.AddScoped<CartsService>();

        services.AddScoped<CartItemsService>();

        services.AddScoped<CommonQueriesService>();

        services.AddScoped<OrdersService>();




        return services;
    }
}