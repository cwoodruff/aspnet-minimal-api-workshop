using Microsoft.AspNetCore.Diagnostics;

namespace Roastery.Api.Errors;

/// <summary>
/// In Development, Minimal APIs throw BadHttpRequestException on binding failures
/// (RouteHandlerOptions.ThrowOnBadRequest) instead of silently returning 400.
/// This handler turns that exception into the same ProblemDetails shape as every other error.
/// </summary>
public class BadRequestExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        if (exception is not BadHttpRequestException e) return false;

        httpContext.Response.StatusCode = e.StatusCode;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new() { Title = "Bad request", Detail = e.Message, Status = e.StatusCode }
        });
    }
}
