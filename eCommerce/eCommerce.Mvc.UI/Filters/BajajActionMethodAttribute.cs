using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filters
{
    public class BajajActionMethodAttribute : Attribute, IActionFilter
    {
        void IActionFilter.OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine("action level filter - OnActionExecuted");
        }

        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine("Action level filter - OnActionExecuting");
        }
    }
}