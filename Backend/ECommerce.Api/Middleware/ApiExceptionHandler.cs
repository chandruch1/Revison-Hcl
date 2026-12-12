using System.Security.Authentication;
using ECommerce.Api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Middleware;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title, detail) = exception switch
        {
            AuthenticationException => (StatusCodes.Status401Unauthorized, "Unauthorized", "The authenticated user identity is invalid."),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Forbidden", "You are not allowed to perform this operation."),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict", exception.Message),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "Invalid Request", exception.Message),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found", exception.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid Request", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", "The request could not be completed.")
        };

        if (status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing {RequestPath}", httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning("Request to {RequestPath} failed with status {StatusCode} ({ExceptionType})",
                httpContext.Request.Path, status, exception.GetType().Name);
        }

        httpContext.Response.StatusCode = status;
        var problemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };
        var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });

        return true;
    }
}
