using System.Net;
using System.Text.Json;
using Middleware.Rentix.Interno.Business.Exceptions;

namespace Middleware.Rentix.Interno.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var status = exception switch
        {
            RentixConfigurationException ex => ex.StatusCode,
            TaskCanceledException => StatusCodes.Status504GatewayTimeout,
            OperationCanceledException => 499,
            _ => StatusCodes.Status500InternalServerError
        };

        var message = exception switch
        {
            RentixConfigurationException ex => ex.Message,
            TaskCanceledException => "Tiempo de espera agotado al invocar el microservicio.",
            OperationCanceledException => "Operación cancelada.",
            _ => "Error interno del middleware."
        };

        if (status >= 500)
            _logger.LogError(exception, "Error en middleware interno");
        else
            _logger.LogWarning(exception, "Error de integración: {Message}", message);

        if (context.Response.HasStarted)
            return;

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            success = false,
            message,
            errors = Array.Empty<string>()
        }));
    }
}
