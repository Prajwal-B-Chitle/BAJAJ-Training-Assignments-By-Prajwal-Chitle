using eCommerce.Application.Service;
using eCommerce.Application.Services;
using eCommerce.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Products.Controllers;

[Area("Products")]
public class HomeController : Controller
{
    private readonly ProductsService _productService;
    private readonly CategoryService _categoryService;
    private readonly IMemoryCache _memoryCache;

    public HomeController(
        ProductsService productService,
        CategoryService categoryService,
        IMemoryCache memoryCache)
    {
        _productService = productService;
        _categoryService = categoryService;
        _memoryCache = memoryCache;
    }

    private async Task<IEnumerable<Product>> GetCachedProductsAsync()
    {
        if (!_memoryCache.TryGetValue("ProductsCache",
            out IEnumerable<Product>? products) || products == null)
        {
            products = await _productService.GetAllProductsAsync();

            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };

            _memoryCache.Set("ProductsCache", products, options);
        }

        return products;
    }

    private async Task<IEnumerable<Category>> GetCachedCategoriesAsync()
    {
        if (!_memoryCache.TryGetValue("CategoriesCache",
            out IEnumerable<Category>? categories) || categories == null)
        {
            categories = await _categoryService.GetAllCategoriesAsync();

            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };

            _memoryCache.Set("CategoriesCache", categories, options);
        }

        return categories;
    }

    public async Task<IActionResult> Index(
        string? search,
        string? category,
        string? gender,
        string? sort,
        string? priceRange,
        int page = 1)
    {
        var products = await GetCachedProductsAsync();
        var categories = await GetCachedCategoriesAsync();

        ViewBag.Categories = categories;
        ViewBag.SelectedCategory = category;
        ViewBag.SelectedGender = gender;
        ViewBag.SearchTerm = search;
        ViewBag.SelectedPriceRange = priceRange;
        ViewBag.SelectedSort = sort;

        var query = products.AsQueryable();

        // Search Filtering
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (p.Description != null &&
                    p.Description.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        // Category Filtering
        if (!string.IsNullOrWhiteSpace(category)
            && int.TryParse(category, out int catId))
        {
            query = query.Where(p => p.CategoryId == catId);
        }

        // Gender Filtering
        if (!string.IsNullOrWhiteSpace(gender))
        {
            query = query.Where(p =>
                p.Gender != null &&
                p.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase));
        }

        // Price Range Filtering
        switch (priceRange)
        {
            case "0-1000":
                query = query.Where(p =>
                    p.UnitPrice * (100 - p.Discount) / 100.0 < 1000);
                break;

            case "1000-1500":
                query = query.Where(p =>
                    p.UnitPrice * (100 - p.Discount) / 100.0 >= 1000 &&
                    p.UnitPrice * (100 - p.Discount) / 100.0 < 1500);
                break;

            case "1500-2000":
                query = query.Where(p =>
                    p.UnitPrice * (100 - p.Discount) / 100.0 >= 1500 &&
                    p.UnitPrice * (100 - p.Discount) / 100.0 < 2000);
                break;

            case "2000-3000":
                query = query.Where(p =>
                    p.UnitPrice * (100 - p.Discount) / 100.0 >= 2000 &&
                    p.UnitPrice * (100 - p.Discount) / 100.0 < 3000);
                break;

            case "3000-5000":
                query = query.Where(p =>
                    p.UnitPrice * (100 - p.Discount) / 100.0 >= 3000 &&
                    p.UnitPrice * (100 - p.Discount) / 100.0 < 5000);
                break;

            case "5000+":
                query = query.Where(p =>
                    p.UnitPrice * (100 - p.Discount) / 100.0 >= 5000);
                break;
        }

        // Sorting
        if (sort == "price_asc")
        {
            query = query.OrderBy(p => p.UnitPrice)
                         .ThenBy(p => p.ProductId);
        }
        else if (sort == "price_desc")
        {
            query = query.OrderByDescending(p => p.UnitPrice)
                         .ThenBy(p => p.ProductId);
        }
        else if (sort == "discount")
        {
            query = query.OrderByDescending(p => p.Discount)
                         .ThenBy(p => p.ProductId);
        }
        else
        {
            query = query.OrderByDescending(p => p.ProductId);
        }

        // Pagination
        int pageSize = 6;

        int totalProducts = query.Count();

        int totalPages = (int)Math.Ceiling(
            (double)totalProducts / pageSize);

        page = Math.Clamp(page, 1, Math.Max(1, totalPages));

        var paginatedProducts = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalProducts = totalProducts;
        ViewBag.PageSize = pageSize;

        // AJAX Request
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Index", paginatedProducts);
        }

        // Normal Request
        return View(paginatedProducts);
    }

    public IActionResult CatWiseProducts(int id, int page = 1)
    {
        return RedirectToAction(nameof(Index), new
        {
            category = id,
            page
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var products = await GetCachedProductsAsync();

        var product = products.FirstOrDefault(p => p.ProductId == id)
                      ?? await _productService.GetProductDetailsAsync(id);

        if (product == null)
        {
            return View(null);
        }

        // Related Products
        var related = products
            .Where(p => p.ProductId != id &&
                        p.CategoryId == product.CategoryId)
            .Take(4)
            .ToList();

        if (related.Count < 4)
        {
            var more = products
                .Where(p => p.ProductId != id &&
                            !related.Any(r => r.ProductId == p.ProductId))
                .Take(4 - related.Count);

            related.AddRange(more);
        }

        ViewBag.RelatedProducts = related;

        return View(product);
    }
}