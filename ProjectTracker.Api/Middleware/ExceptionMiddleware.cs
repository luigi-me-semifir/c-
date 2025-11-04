using ProjectTracker.Domain.Exceptions;
using System.Text.Json;

namespace ProjectTracker.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        object response;

        switch (exception)
        {
            case NotFoundException notFound:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                response = new { message = notFound.Message, errorCode = notFound.ErrorCode };
                break;

            case ValidationException validation:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response = new { message = validation.Message, errors = validation.Errors };
                break;

            case DomainException domain:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response = new { message = domain.Message, errorCode = domain.ErrorCode };
                break;

            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                response = new {        
                     message = exception.Message,
                    details = exception.StackTrace,
                    type = exception.GetType().Name
                };
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}