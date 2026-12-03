using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Service;

public class ProductsService
{

    private readonly ICommonRepository<Product> _productRepository;

    public ProductsService(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    } 



    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<Product> GetProductDetailsAsync(int productId)
    {
        return await _productRepository.GetByIdAsync(productId);
    }
}
