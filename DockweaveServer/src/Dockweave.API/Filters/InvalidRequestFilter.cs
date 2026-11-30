using Dockweave.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Dockweave.API.Filters;

public sealed class InvalidRequestFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            throw new BadRequestException("invalid_request");
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
