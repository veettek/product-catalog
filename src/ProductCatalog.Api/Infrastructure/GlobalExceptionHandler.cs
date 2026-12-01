using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Infrastructure;

/// <summary>
/// Translates unhandled exceptions into RFC 9457 <c>ProblemDetails</c> responses.
/// </summary>
/// <remarks>
/// Centralizing error handling keeps controllers free of repetitive try/catch blocks
/// and guarantees a consistent error format for API clients. Internal details
/// (messages, stack traces) of unexpected errors are never exposed to the client.
/// </remarks>
/// <param name="problemDetailsService">Writes ProblemDetails responses.</param>
/// <param name="logger">Logger.</param>
public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            DuplicateProductCodeException duplicate => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Product code already exists.",
                Detail = duplicate.Message,
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
            },
        };

        if (problemDetails.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning("Request {Method} {Path} failed: {Message}",
                httpContext.Request.Method, httpContext.Request.Path, exception.Message);
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception,
        });
    }
}
