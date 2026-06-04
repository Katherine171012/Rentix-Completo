using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;

namespace Middleware.Rentix.Business.Orchestrators;

public interface IBookingCatalogoProxyOrchestrator
{
    Task<DownstreamResult<BookingCategoriasListaDataDto>> ListarCategoriasAsync(int page, int limit, CancellationToken cancellationToken = default);
    Task<DownstreamResult<BookingExtrasListaDataDto>> ListarExtrasAsync(int page, int limit, CancellationToken cancellationToken = default);
}

public interface IBookingLocalizacionesProxyOrchestrator
{
    Task<DownstreamResult<BookingLocalizacionesListaDataDto>> ListarAsync(int? idCiudad, int? page, int? limit, CancellationToken cancellationToken = default);
    Task<DownstreamResult<BookingLocalizacionDetalleDataDto>> ObtenerAsync(int idLocalizacion, CancellationToken cancellationToken = default);
}
