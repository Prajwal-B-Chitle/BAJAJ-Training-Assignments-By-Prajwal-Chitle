using Microsoft.Extensions.DependencyInjection;
using PO.Application.Contracts;
using PO.Entities;

namespace PO.Repository;

public static class RepositoryExtensions
{

    public static IServiceCollection AddRepositoryRegistrations(this IServiceCollection collections)
    {
        collections.AddScoped<ICommonRepository<Customer>,CommonRepository<Customer>>();
        collections.AddScoped <ICommonRepository<Order>,CommonRepository<Order>>();
        collections.AddScoped <ICommonRepository<Invoice>,CommonRepository<Invoice>>();

        return collections;
    }

}
