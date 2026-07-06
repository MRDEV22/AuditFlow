using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Middleware;

public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var correlationId = context.TraceIdentifier;
            logger.LogError(exception, "Unhandled API error {CorrelationId}", correlationId);

            // Lab 03: returning exception details is unsafe and makes the public contract unstable.
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Unexpected error",
                Detail = exception.Message,
                Extensions = { ["correlationId"] = correlationId }
            });
        }
    }
}
