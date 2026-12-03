namespace eCommerce.Mvc.UI.CustomMiddlewares;

public class LoggingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine($"Before class Middleware: {context.Request.Path}");
        await next(context);
        Console.WriteLine($"After class: {context.Response.StatusCode}");
    }
}