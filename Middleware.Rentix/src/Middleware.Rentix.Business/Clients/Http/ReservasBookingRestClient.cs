using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Business.Clients.Http;

public sealed class ReservasBookingRestClient : RentixHttpClientBase, IReservasBookingRestClient
{
    public ReservasBookingRestClient(
        IHttpClientFactory httpClientFactory,
        IOptions<RentixServicesOptions> options,
        ILogger<ReservasBookingRestClient> logger)
        : base(httpClientFactory, options, logger)
    {
    }

    public Task<DownstreamResult<BookingDisponibilidadDataDto>> VerificarDisponibilidadAsync(
        int idVehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken = default)
    {
        var path =
            $"api/v2/booking/reservas/{idVehiculo}/disponibilidad" +
            $"?fechaRecogida={Uri.EscapeDataString(fechaRecogida)}" +
            $"&fechaDevolucion={Uri.EscapeDataString(fechaDevolucion)}" +
            $"&idLocalizacion={idLocalizacion}";
        return GetBookingAsync<BookingDisponibilidadDataDto>(RentixHttpClientNames.Reservas, path, cancellationToken);
    }

    public Task<DownstreamResult<BookingCrearReservaDataDto>> CrearReservaAsync(
        BookingCrearReservaRequestDto request,
        BookingCrearReservaContext? grpcContext = null,
        CancellationToken cancellationToken = default) =>
        PostBookingAsync<BookingCrearReservaRequestDto, BookingCrearReservaDataDto>(
            RentixHttpClientNames.Reservas,
            "api/v2/booking/reservas",
            request,
            cancellationToken);

    public Task<DownstreamResult<BookingConsultaReservaDataDto>> ConsultarReservaAsync(
        string codigoReserva,
        CancellationToken cancellationToken = default) =>
        GetBookingAsync<BookingConsultaReservaDataDto>(
            RentixHttpClientNames.Reservas,
            $"api/v2/booking/reservas/{Uri.EscapeDataString(codigoReserva)}",
            cancellationToken);
}
