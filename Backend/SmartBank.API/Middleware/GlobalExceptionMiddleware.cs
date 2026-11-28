
using SmartBank.API.DTOs;
using SmartBank.API.Exceptions;
using System.Net;
using System.Text.Json;

namespace SmartBank.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            _logger.LogError(ex,"Request failed. TraceId: {TraceId}", context.TraceIdentifier);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context,Exception exception)
    {
        context.Response.Clear();

        var statusCode = exception switch
        {
            NotFoundException => HttpStatusCode.NotFound,

            DuplicateResourceException => HttpStatusCode.Conflict,

            BusinessRuleException => HttpStatusCode.BadRequest,

            _ => HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var message = statusCode == HttpStatusCode.InternalServerError
            ? "An unexpected server error occurred."
            : exception.Message;

        var response = ApiResponseDto<object>.ErrorResponse(
            message,
            (int)statusCode,
            context.TraceIdentifier
        );

        var jsonResponse = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(jsonResponse);
    }
}
