using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;

namespace Middleware.Rentix.Business.Clients.Http;

public interface ICatalogoBookingRestClient
{
    Task<DownstreamResult<BookingVehiculosListaDataDto>> BuscarVehiculosAsync(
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

    Task<DownstreamResult<BookingVehiculoDetalleDataDto>> ObtenerVehiculoAsync(
        int idVehiculo,
        CancellationToken cancellationToken = default);

    Task<DownstreamResult<BookingCategoriasListaDataDto>> ListarCategoriasAsync(
        int page,
        int limit,
        CancellationToken cancellationToken = default);

    Task<DownstreamResult<BookingExtrasListaDataDto>> ListarExtrasAsync(
        int page,
        int limit,
        CancellationToken cancellationToken = default);
}
