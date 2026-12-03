using Microsoft.AspNetCore.Mvc;
using FirstMvcApp.Models;
using FirstMvcApp.Models.VM;
namespace FirstMvcApp.Controllers;

public class EmployeesController : Controller
{
    private readonly List<Employee> _employees;
    private readonly List<Customer> _customers;
    public EmployeesController()
    {
        _employees = new()
        {
            new Employee { EmployeeId = 1, EmployeeName = "Aditya", City = "Wardha" },
            new Employee { EmployeeId = 2, EmployeeName = "Sahil", City = "Amravati" },
            new Employee { EmployeeId = 3, EmployeeName = "Yash", City = "Amravati" },
            new Employee { EmployeeId = 4, EmployeeName = "Rohit", City = "Pune" }
        };

        _customers = new()
        {
            new Customer(){ CustomerId = 1001 , CustomerName = "Manisha Sharma", City = "Delhi"},
            new Customer(){ CustomerId = 1002 , CustomerName = "sahil", City = "Pune"},
            new Customer(){ CustomerId = 1001 , CustomerName = "Prajwal", City = "Banglore"},
            new Customer(){ CustomerId = 1002 , CustomerName = "Rahul", City = "Mumbai"}
        };
    }

    public IActionResult Index()
    {
        return Content("<h1>Welcome to Bajaj Finserv! </h1><hr/><h6>A Core Development Centre! Pune! </h6>", "text/html");
    }

    public IActionResult File()
    {
        return File("~/css/site.css", "text/css");
    }

    public IActionResult Data()
    {
        return Json(_employees);
    }
    public IActionResult Office()
    {
        return View();
    }
    public IActionResult List()
    {
        if(ModelState.IsValid)
        //ViewBag.PageTitle = "Welcome to Bajaj Employee List";
        //ViewBag.PageSubTitle = "Core Development Member of ODC! Pune!";

        //ViewData["PageTitle"] = "Welcome to Bajaj Employee List";
        //ViewData["PageSubTitle"] = "Core Development Member of ODC! Hyderabad!";

        TempData["PageTitle"] = "Welcome to Bajaj Employee List";
        TempData["PageSubTitle"] = "Core Development Member of ODC! Bombay!";

        return View(_employees);
    }

    public IActionResult Chennai()
    {

        ViewBag.One = "This is ViewBag Object!";
        ViewData["Two"] = "This is ViewData Object";
        TempData["Three"] = "This is TempData Object";
        return RedirectToAction("Banglore");
    }

    public IActionResult Banglore()
    {
        return View();
    }

    public IActionResult EmployeeCustomers()
    {
        CustomerEmployeeVM customerEmployeeVM = new CustomerEmployeeVM()
        {
            Customers = _customers,
            Employees = _employees

        };
        return View(customerEmployeeVM);
    }
    
}
