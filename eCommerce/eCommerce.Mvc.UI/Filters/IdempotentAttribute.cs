using System.Text.Json;
using eCommerce.Mvc.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Mvc.UI.Filters;

public class IdempotentAttribute : Attribute, IAsyncActionFilter
{
    public const string HeaderName = "Idempotency-Key";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string rawKey = context.HttpContext.Request.Headers[HeaderName].ToString();

        if (!Guid.TryParse(rawKey, out var keyGuid))
        {
            context.Result = new BadRequestObjectResult(new
            {
                success = false,
                message = "A valid Idempotency-Key header is required."
            });
            return;
        }

        string key = keyGuid.ToString();

        var service = context.HttpContext.RequestServices.GetRequiredService<IdempotencyService>();

        string fingerprint = JsonSerializer.Serialize(
            new SortedDictionary<string, object?>(context.ActionArguments));

        var begin = await service.BeginAsync(key, fingerprint);

        if (begin.Outcome == IdempotencyOutcome.Replay)
        {
            context.Result = begin.SavedResult;
            return;
        }

        if (begin.Outcome == IdempotencyOutcome.Conflict)
        {
            context.Result = new ConflictObjectResult(new
            {
                success = false,
                message = "This request could not be processed. Please try again."
            });
            return;
        }

        bool finished = false;
        try
        {
            var executed = await next();

            if (executed.Exception == null && executed.Result != null)
            {
                if (executed.Result is not (ObjectResult or JsonResult))
                {
                    throw new InvalidOperationException(
                        "Actions marked [Idempotent] must return JSON or an ObjectResult.");
                }

                service.Complete(key, executed.Result);
                finished = true;
            }
        }
        finally
        {
            if (!finished)
            {
                service.Fail(key);
            }
        }
    }
}