using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Clients.Http;

namespace Middleware.Rentix.Business.Orchestrators;

public sealed class BookingCatalogoProxyOrchestrator : IBookingCatalogoProxyOrchestrator
{
    private readonly ICatalogoBookingRestClient _catalogo;

    public BookingCatalogoProxyOrchestrator(ICatalogoBookingRestClient catalogo) => _catalogo = catalogo;

    public Task<DownstreamResult<BookingCategoriasListaDataDto>> ListarCategoriasAsync(int page, int limit, CancellationToken cancellationToken = default) =>
        _catalogo.ListarCategoriasAsync(page, limit, cancellationToken);

    public Task<DownstreamResult<BookingExtrasListaDataDto>> ListarExtrasAsync(int page, int limit, CancellationToken cancellationToken = default) =>
        _catalogo.ListarExtrasAsync(page, limit, cancellationToken);
}

public sealed class BookingLocalizacionesProxyOrchestrator : IBookingLocalizacionesProxyOrchestrator
{
    private readonly ILocalizacionesBookingRestClient _localizaciones;

    public BookingLocalizacionesProxyOrchestrator(ILocalizacionesBookingRestClient localizaciones) =>
        _localizaciones = localizaciones;

    public Task<DownstreamResult<BookingLocalizacionesListaDataDto>> ListarAsync(
        int? idCiudad,
        int? page,
        int? limit,
        CancellationToken cancellationToken = default) =>
        _localizaciones.ListarAsync(idCiudad, page, limit, cancellationToken);

    public Task<DownstreamResult<BookingLocalizacionDetalleDataDto>> ObtenerAsync(
        int idLocalizacion,
        CancellationToken cancellationToken = default) =>
        _localizaciones.ObtenerAsync(idLocalizacion, cancellationToken);
}
