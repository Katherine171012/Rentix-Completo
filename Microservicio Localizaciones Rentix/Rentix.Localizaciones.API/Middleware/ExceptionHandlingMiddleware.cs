using System.Net;
using System.Text.Json;
using Rentix.Localizaciones.API.Models.Common;
using Rentix.Localizaciones.Business.Exceptions;
using Rentix.Localizaciones.Business.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Rentix.Localizaciones.API.Middleware;

public class ExceptionHandlingMiddleware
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
            _logger.LogError(exception, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            ValidationException validationException => (
                HttpStatusCode.BadRequest,
                new ApiErrorResponse(validationException.Message, validationException.Errors)),

            NotFoundException => (
                HttpStatusCode.NotFound,
                new ApiErrorResponse(exception.Message)),

            UnauthorizedBusinessException => (
                HttpStatusCode.Unauthorized,
                new ApiErrorResponse(exception.Message)),

            ForbiddenBusinessException => (
                HttpStatusCode.Forbidden,
                new ApiErrorResponse(exception.Message)),

            ConflictException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse(exception.Message)),

            DbUpdateConcurrencyException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse("El registro fue modificado por otro proceso. Intente nuevamente.")),

            DbUpdateException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse("No se pudo guardar por una restricción de datos o conflicto de integridad.")),

            BusinessException => (
                HttpStatusCode.BadRequest,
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

            _ => (
                HttpStatusCode.InternalServerError,
                new ApiErrorResponse("Ocurrio un error interno en el servidor."))
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}
