using Microsoft.AspNetCore.Mvc;
using FirstMvcApp.Models;

namespace FirstMvcApp.Controllers;

public class CustomersController : Controller
{
    private readonly List<Customer> _customers = new()
    {
        new Customer { CustomerId = 1, CustomerName = "Aarav", City = "Pune" },
        new Customer { CustomerId = 2, CustomerName = "Isha", City = "Mumbai" },
        new Customer { CustomerId = 3, CustomerName = "Rohan", City = "Nagpur" },
        new Customer { CustomerId = 4, CustomerName = "Meera", City = "Wardha" }
    };

    public IActionResult Office()
    {
        return View();
    }

    public IActionResult Data()
    {
        return Json(_customers);
    }

    public IActionResult List()
    {
        return View(_customers);
    }
}
