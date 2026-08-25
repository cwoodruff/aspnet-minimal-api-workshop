using Microsoft.AspNetCore.Diagnostics;
using Roastery.Api.Domain;

namespace Roastery.Api.Errors;

/// <summary>Translates domain exceptions into ProblemDetails responses.</summary>
public class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        if (exception is not InvalidOrderTransitionException e) return false;

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new()
            {
                Title = "Invalid order transition",
                Detail = e.Message,
                Status = StatusCodes.Status409Conflict,
                Extensions = { ["from"] = e.From.ToString(), ["to"] = e.To.ToString() }
            }
        });
    }
}
