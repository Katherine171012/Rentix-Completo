using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.API.Models.Common;
using Rentix.Seguridad.Business.Exceptions;

namespace Rentix.Seguridad.API.Middleware;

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
            ConflictException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse(exception.Message)),
            DbUpdateConcurrencyException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse("El registro fue modificado por otro proceso. Intente nuevamente.")),
            DbUpdateException => (
                HttpStatusCode.Conflict,
                new ApiErrorResponse("No se pudo guardar por una restricción de datos o conflicto de integridad.")),
            UnauthorizedBusinessException => (
                HttpStatusCode.Unauthorized,
                new ApiErrorResponse(exception.Message)),
            BusinessException => (
                HttpStatusCode.BadRequest,
                new ApiErrorResponse(exception.Message)),
            _ => (
                HttpStatusCode.InternalServerError,
                new ApiErrorResponse("Ocurrio un error interno en el servidor."))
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
