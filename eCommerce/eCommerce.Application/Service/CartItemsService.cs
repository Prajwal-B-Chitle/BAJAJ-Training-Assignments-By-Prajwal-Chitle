
using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Service;

public class CartItemsService
{
    private readonly ICommonRepository<CartItem> _cartItemRepository;

    public CartItemsService(ICommonRepository<CartItem> cartItemRepository)
    {
        _cartItemRepository = cartItemRepository;
    }

    public async Task<IEnumerable<CartItem>> GetCartItemsByCartId(int cartId)
    {
        return (await _cartItemRepository.GetAllAsync())
            .Where(ci => ci.CartId == cartId);
    }

    public async Task<int> AddNewCartItem(CartItem cartItem)
    {
        return await _cartItemRepository.AddAsync(cartItem);
    }

    public async Task<int> UpdateCartItemQuantity(int cartItemId, int quantity)
    {
        if (quantity < 1 || quantity > 10)
        {
            return 0;
        }

        var cartItem = await _cartItemRepository.GetByIdAsync(cartItemId);

        if (cartItem == null)
        {
            return 0;
        }

        cartItem.Quantity = quantity;

        return await _cartItemRepository.UpdateAsync(cartItem);
    }

    public async Task<int> RemoveCartItem(int cartItemId)
    {
        return await _cartItemRepository.DeleteAsync(cartItemId);
    }

    public async Task<int> EmptyCart(int cartId)
    {
        var items = (await _cartItemRepository.GetAllAsync())
            .Where(ci => ci.CartId == cartId)
            .ToList();

        int count = 0;
        foreach (var item in items)
        {
            count += await _cartItemRepository.DeleteAsync(item.CartItemId);
        }
        return count;
    }
}
