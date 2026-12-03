using eCommerce.Application.Service;
using eCommerce.Application.Services;
using eCommerce.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Categories.Controllers;

[Area("Categories")]
public class HomeController : Controller
{
    private readonly CategoryService _categoryService;
    private readonly ProductsService _productService;
    private readonly IMemoryCache _memoryCache;

    public HomeController(CategoryService categoryService, ProductsService productService, IMemoryCache memoryCache)
    {
        _categoryService = categoryService;
        _productService = productService;
        _memoryCache = memoryCache;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Shoe Categories";

        if (!_memoryCache.TryGetValue("CategoriesCache", out IEnumerable<Category>? categories) || categories == null)
        {
            categories = await _categoryService.GetAllCategoriesAsync();
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };
            _memoryCache.Set("CategoriesCache", categories, options);
        }

        // Load cached products for bottom suggestions
        if (!_memoryCache.TryGetValue("ProductsCache", out IEnumerable<Product>? products) || products == null)
        {
            products = await _productService.GetAllProductsAsync();
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };
            _memoryCache.Set("ProductsCache", products, options);
        }

        ViewBag.Suggestions = products?.Take(4).ToList() ?? new List<Product>();

        return View(categories);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Category category)
    {
        if (ModelState.IsValid)
        {
            int result = await _categoryService.RegisterNewCategory(category);
            if (result > 0)
            {
                _memoryCache.Remove("CategoriesCache");
                return RedirectToAction("Index");
            }
        }
        return View(category);
    }
}
