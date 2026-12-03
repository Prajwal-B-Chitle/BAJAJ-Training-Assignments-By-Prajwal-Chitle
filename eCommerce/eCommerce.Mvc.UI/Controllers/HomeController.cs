using System.Diagnostics;
using eCommerce.Application.Service;
using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Mvc.UI.Filters;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Controllers
{
    [BajajController]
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

        [BajajActionMethod]
        public async Task<IActionResult> Index()
        {
            HttpContext.Session.SetString("Initialized", "true");

            if (!_memoryCache.TryGetValue("ProductsCache", out List<Product>? products) || products == null)
            {
                products = await _productService.GetAllProductsAsync();
                var options = new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                    SlidingExpiration = TimeSpan.FromMinutes(10)
                };
                _memoryCache.Set("ProductsCache", products, options);
            }

            if (!_memoryCache.TryGetValue("CategoriesCache", out List<Category>? categories) || categories == null)
            {
                categories = (await _categoryService.GetAllCategoriesAsync()).ToList();
                var options = new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                    SlidingExpiration = TimeSpan.FromMinutes(10)
                };
                _memoryCache.Set("CategoriesCache", categories, options);
            }

            ViewBag.Categories = categories;
            ViewBag.Deals = products.Where(p => p.Discount > 0)
                                    .OrderByDescending(p => p.Discount)
                                    .Take(4).ToList();

            // Show every shoe in loop on the home page
            return View(products.OrderByDescending(p => p.ProductId).ToList());
        }

        public IActionResult Privacy()
        {
            throw new Exception("This is my test exception!");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}