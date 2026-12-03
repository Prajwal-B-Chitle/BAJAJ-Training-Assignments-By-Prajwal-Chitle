using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Areas.Customers.Controllers;


[Area("Customers")]  // so its not belong to root area
public class HomeController : Controller
{
    // GET
    [Authorize(Roles = "Admin")]
    public IActionResult Index()
    {
        return View();
    }
}