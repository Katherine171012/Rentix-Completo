using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;

namespace Middleware.Rentix.Business.Orchestrators;

public interface IBookingVehiculosOrchestrator
{
    Task<DownstreamResult<BookingVehiculosListaDataDto>> BuscarConDisponibilidadRealAsync(
        int idLocalizacion,
        string? fechaRecogida,
        string? fechaDevolucion,
        string? nombreCategoria,
        string? nombreMarca,
        string? transmision,
        string? sort,
        int page,
        int limit,
        CancellationToken cancellationToken = default);

    Task<DownstreamResult<BookingVehiculoDetalleDataDto>> ObtenerDetalleAsync(
        int idVehiculo,
        CancellationToken cancellationToken = default);
}
