using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filters;

public class BajajControllerAttribute : Attribute , IActionFilter 
{

    void IActionFilter.OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("Controller level filter - OnActionExecuted");
    }

    void IActionFilter.OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("Controller level filter - OnActionExecuting");
    }

}
