using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;

namespace Middleware.Rentix.Business.Clients.Http;

public interface IReservasBookingRestClient
{
    Task<DownstreamResult<BookingDisponibilidadDataDto>> VerificarDisponibilidadAsync(
        int idVehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken = default);

    Task<DownstreamResult<BookingCrearReservaDataDto>> CrearReservaAsync(
        BookingCrearReservaRequestDto request,
        BookingCrearReservaContext? grpcContext = null,
        CancellationToken cancellationToken = default);

    Task<DownstreamResult<BookingConsultaReservaDataDto>> ConsultarReservaAsync(
        string codigoReserva,
        CancellationToken cancellationToken = default);
}
