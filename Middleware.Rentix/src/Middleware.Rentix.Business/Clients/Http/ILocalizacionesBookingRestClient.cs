using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;

namespace Middleware.Rentix.Business.Clients.Http;

public interface ILocalizacionesBookingRestClient
{
    Task<DownstreamResult<BookingLocalizacionesListaDataDto>> ListarAsync(
        int? idCiudad,
        int? page,
        int? limit,
        CancellationToken cancellationToken = default);

    Task<DownstreamResult<BookingLocalizacionDetalleDataDto>> ObtenerAsync(
        int idLocalizacion,
        CancellationToken cancellationToken = default);
}
