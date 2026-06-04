using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rentix.Clientes.API.Models.Common;
using Rentix.Clientes.Business.Exceptions;
using Rentix.Clientes.Business.Helpers;

namespace Rentix.Clientes.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            LogUnhandledException(context, exception);
            await HandleExceptionAsync(context, exception, _environment);
        }
    }

    private void LogUnhandledException(HttpContext context, Exception exception)
    {
        _logger.LogError(
            exception,
            "Excepción no controlada en {Method} {Path}. Tipo={ExceptionType} Mensaje={ExceptionMessage}",
            context.Request.Method,
            context.Request.Path,
            exception.GetType().FullName,
            exception.Message);

        var inner = exception.InnerException;
        while (inner is not null)
        {
            _logger.LogError(
                "InnerException: Tipo={ExceptionType} Mensaje={ExceptionMessage}",
                inner.GetType().FullName,
                inner.Message);
            inner = inner.InnerException;
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception, IHostEnvironment environment)
    {
        var (statusCode, response) = exception switch
        {
            ValidationException validationException => (
                HttpStatusCode.BadRequest,
                new ApiErrorResponse(validationException.Message, validationException.Errors)),
            NotFoundException => (
                HttpStatusCode.NotFound,
                new ApiErrorResponse(exception.Message)),
            ConflictException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse(exception.Message)),
            DatabaseTimeoutException => (
                HttpStatusCode.ServiceUnavailable,
                new ApiErrorResponse(exception.Message)),
            OperationCanceledException or TaskCanceledException when DatabaseOperationHelper.IsDatabaseTimeout(exception) => (
                HttpStatusCode.ServiceUnavailable,
                new ApiErrorResponse("La operación de base de datos excedió el tiempo de espera. Intente nuevamente.")),
            _ when DatabaseOperationHelper.IsDatabaseTimeout(exception) => (
                HttpStatusCode.ServiceUnavailable,
                new ApiErrorResponse("La operación de base de datos excedió el tiempo de espera. Intente nuevamente.")),
            DbUpdateConcurrencyException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse("El registro fue modificado por otro proceso. Intente nuevamente.")),
            DbUpdateException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse("No se pudo guardar por una restricción de datos o conflicto de integridad.")),
            BusinessException => (
                HttpStatusCode.BadRequest,
                new ApiErrorResponse(exception.Message)),
            _ => (
                HttpStatusCode.InternalServerError,
                new ApiErrorResponse(
                    environment.IsDevelopment()
                        ? $"{exception.GetType().Name}: {exception.Message}"
                        : "Ocurrio un error interno en el servidor."))
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
