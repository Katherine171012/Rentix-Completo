using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rentix.Reservas.API.Models.Common;
using Rentix.Reservas.Business.DTOs.Booking.Common;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Helpers;

namespace Rentix.Reservas.API.Middleware;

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
            "Excepción no controlada en {Method} {Path}. Detalle={DatabaseDetail}",
            context.Request.Method,
            context.Request.Path,
            DatabaseExceptionHelper.Describe(exception));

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

    private static bool EsRutaBookingV2(PathString path) =>
        path.StartsWithSegments("/api/v2/booking");

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception, IHostEnvironment environment)
    {
        var isBooking = EsRutaBookingV2(context.Request.Path);

        var (statusCode, message, errors, legacyResponse) = exception switch
        {
            BookingValidationException bookingValidation => (
                bookingValidation.EsFechasInvalidas ? HttpStatusCode.UnprocessableEntity : HttpStatusCode.BadRequest,
                bookingValidation.Message,
                null,
                (object)new ApiErrorResponse(bookingValidation.Message)),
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
            DbUpdateException dbUpdate => (
                HttpStatusCode.Conflict,
                DatabaseExceptionHelper.MapDbUpdateMessage(dbUpdate),
                null,
                (object)new ApiErrorResponse(
                    environment.IsDevelopment()
                        ? DatabaseExceptionHelper.MapDbUpdateMessage(dbUpdate)
                        : "No se pudo guardar por una restricción de datos o conflicto de integridad.")),
            BusinessException => (
                HttpStatusCode.BadRequest,
                exception.Message,
                null,
                (object)new ApiErrorResponse(exception.Message)),
            DatabaseTimeoutException => (
                HttpStatusCode.ServiceUnavailable,
                exception.Message,
                null,
                (object)new ApiErrorResponse(exception.Message)),
            OperationCanceledException or TaskCanceledException when DatabaseOperationHelper.IsDatabaseTimeout(exception) => (
                HttpStatusCode.ServiceUnavailable,
                "La operación de base de datos excedió el tiempo de espera. Intente nuevamente.",
                null,
                (object)new ApiErrorResponse("La operación de base de datos excedió el tiempo de espera. Intente nuevamente.")),
            _ when DatabaseOperationHelper.IsDatabaseTimeout(exception) => (
                HttpStatusCode.ServiceUnavailable,
                "La operación de base de datos excedió el tiempo de espera. Intente nuevamente.",
                null,
                (object)new ApiErrorResponse("La operación de base de datos excedió el tiempo de espera. Intente nuevamente.")),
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
            var bookingError = new BookingApiErrorResponse
            {
                Status = (int)statusCode,
                Mensaje = message
            };
            var bookingJson = JsonSerializer.Serialize(bookingError, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });
            await context.Response.WriteAsync(bookingJson);
            return;
        }

        var json = JsonSerializer.Serialize(legacyResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
