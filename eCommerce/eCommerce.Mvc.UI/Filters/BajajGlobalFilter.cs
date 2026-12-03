using Microsoft.AspNetCore.Mvc.Filters;
namespace eCommerce.Mvc.UI.Filters;

public class BajajGlobalFilter:IActionFilter
{

    void IActionFilter.OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("I am global filter - OnActionExecuted");
    }

    void IActionFilter.OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("I am global filter - OnActionExecuting");
    }
}
