
using eCommerce.Domain.ViewModels;
using eCommerce.Application.Contracts;
using eCommerce.Domain;
using eCommerce.Dal;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

public class CommonQueriesRepository : ICommonQueriesRepository
{
    private readonly ECommerceDbContext _dbContext;

    public CommonQueriesRepository(ECommerceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<YourCartVm>> GetAllCartItemsAsync(int cartId)
    {
        var yourCartItems =
            from cart in _dbContext.Carts
            join cartItem in _dbContext.CartItems
                on cart.CartId equals cartItem.CartId
            join product in _dbContext.Products
                on cartItem.ProductId equals product.ProductId
            join category in _dbContext.Categories
                on product.CategoryId equals category.CategoryId
            where cart.CartId == cartId
            select new YourCartVm
            {
                CartItemId = cartItem.CartItemId,
                CartId = cartId,
                ProductId = product.ProductId,
                CategoryName = category.CategoryName,
                ProductName = product.ProductName,
                Price = product.UnitPrice,
                Discount = product.Discount,
                Quantity = cartItem.Quantity,
                Size = cartItem.Size,
                Picture = product.Picture
            };

        return await yourCartItems.ToListAsync();
    }
}
