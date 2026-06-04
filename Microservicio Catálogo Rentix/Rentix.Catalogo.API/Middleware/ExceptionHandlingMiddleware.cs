using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Rentix.Catalogo.API.Models.Booking;
using Rentix.Catalogo.API.Models.Common;
using Rentix.Catalogo.Business.Exceptions;

namespace Rentix.Catalogo.API.Middleware;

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

    private static bool EsRutaBookingV2(PathString path) =>
        path.StartsWithSegments("/api/v2/booking");

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var isBooking = EsRutaBookingV2(context.Request.Path);

        var (statusCode, message, errors, legacyResponse) = exception switch
        {
            ValidationException validationException => (
                HttpStatusCode.BadRequest,
                validationException.Message,
                validationException.Errors,
                (object)new ApiErrorResponse(validationException.Message, validationException.Errors)),
            NotFoundException => (
                HttpStatusCode.NotFound,
                exception.Message,
                null,
                (object)new ApiErrorResponse(exception.Message)),
            ConflictException => (
                HttpStatusCode.Conflict,
                exception.Message,
                null,
                (object)new ApiErrorResponse(exception.Message)),
            DbUpdateConcurrencyException => (
                HttpStatusCode.Conflict,
                "El registro fue modificado por otro proceso. Intente nuevamente.",
                null,
                (object)new ApiErrorResponse("El registro fue modificado por otro proceso. Intente nuevamente.")),
            DbUpdateException => (
                HttpStatusCode.Conflict,
                "No se pudo guardar por una restricción de datos o conflicto de integridad.",
                null,
                (object)new ApiErrorResponse("No se pudo guardar por una restricción de datos o conflicto de integridad.")),
            BusinessException => (
                HttpStatusCode.BadRequest,
                exception.Message,
                null,
                (object)new ApiErrorResponse(exception.Message)),
            _ => (
                HttpStatusCode.InternalServerError,
                "Ocurrio un error interno en el servidor.",
                null,
                (object)new ApiErrorResponse("Ocurrio un error interno en el servidor."))
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        if (isBooking)
        {
            var error = new BookingApiErrorResponse
            {
                Status = (int)statusCode,
                Mensaje = message
            };

            var json = JsonSerializer.Serialize(error, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });

            await context.Response.WriteAsync(json);
            return;
        }

        var legacyJson = JsonSerializer.Serialize(legacyResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(legacyJson);
    }
}
