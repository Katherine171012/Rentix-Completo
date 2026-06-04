using System.Net;

using System.Text.Json;

using Middleware.Rentix.Business.Booking.Common;

using Middleware.Rentix.Business.Exceptions;



namespace Middleware.Rentix.Api.Middleware;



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

            _logger.LogError(exception, "Excepción no controlada en {Method} {Path}", context.Request.Method, context.Request.Path);

            await HandleExceptionAsync(context, exception);

        }

    }



    private static bool EsRutaBookingV2(PathString path) =>

        path.StartsWithSegments("/api/v2/booking");



    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)

    {

        if (!EsRutaBookingV2(context.Request.Path))

        {

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsync("Error interno del servidor.");

            return;

        }



        var (statusCode, message) = MapBookingException(context, exception);



        context.Response.ContentType = "application/json";

        context.Response.StatusCode = (int)statusCode;



        var error = new BookingApiErrorResponse

        {

            Status = (int)statusCode,

            Mensaje = message

        };



        await context.Response.WriteAsync(JsonSerializer.Serialize(error));

    }



    private static (HttpStatusCode StatusCode, string Message) MapBookingException(HttpContext context, Exception exception)

    {

        return exception switch

        {

            BookingValidationException validation => ((HttpStatusCode)validation.StatusCode, validation.Message),

            RentixIntegrationException integration => ((HttpStatusCode)integration.StatusCode, integration.Message),

            RentixConfigurationException configuration => ((HttpStatusCode)configuration.StatusCode, configuration.Message),

            _ when EsCancelacionCliente(context, exception) =>

                (HttpStatusCode.RequestTimeout, "La solicitud fue cancelada por el cliente."),

            _ when EsTimeoutMicroservicio(exception) =>

                (HttpStatusCode.GatewayTimeout,

                    "Tiempo de espera agotado al invocar un microservicio Rentix. " +

                    "Compruebe que el microservicio esté en ejecución, Always On activo y RentixServices__*BaseUrl en Azure."),

            _ => (HttpStatusCode.InternalServerError, "Ocurrió un error interno en el servidor.")

        };

    }



    /// <summary>

    /// HttpClient.Timeout dispara TaskCanceledException sin que el cliente HTTP haya abortado la petición.

    /// </summary>

    private static bool EsTimeoutMicroservicio(Exception exception)

    {

        for (var ex = exception; ex is not null; ex = ex.InnerException)

        {

            if (ex is TimeoutException)

                return true;



            if (ex is TaskCanceledException or OperationCanceledException)

                return true;

        }



        return false;

    }



    private static bool EsCancelacionCliente(HttpContext context, Exception exception)

    {

        if (!context.RequestAborted.IsCancellationRequested)

            return false;



        return RecorrerExcepciones(exception).Any(e => e is OperationCanceledException or TaskCanceledException);

    }



    private static IEnumerable<Exception> RecorrerExcepciones(Exception exception)

    {

        for (var ex = exception; ex is not null; ex = ex.InnerException)

            yield return ex;

    }

}

