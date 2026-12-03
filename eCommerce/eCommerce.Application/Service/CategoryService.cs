using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CategoryService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoryService(ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    // NEW: replaces the commented-out //public async Task<>
    public async Task<int> RegisterNewCategory(Category category)
    {
        return await _categoryRepository.AddAsync(category);
    }
}