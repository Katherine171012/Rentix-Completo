using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Business.Clients.Http;

public sealed class LocalizacionesBookingRestClient : RentixHttpClientBase, ILocalizacionesBookingRestClient
{
    public LocalizacionesBookingRestClient(
        IHttpClientFactory httpClientFactory,
        IOptions<RentixServicesOptions> options,
        ILogger<LocalizacionesBookingRestClient> logger)
        : base(httpClientFactory, options, logger)
    {
    }

    public Task<DownstreamResult<BookingLocalizacionesListaDataDto>> ListarAsync(
        int? idCiudad,
        int? page,
        int? limit,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (idCiudad.HasValue) query.Add($"idCiudad={idCiudad.Value}");
        if (page.HasValue) query.Add($"page={page.Value}");
        if (limit.HasValue) query.Add($"limit={limit.Value}");

        var path = query.Count == 0
            ? "api/v2/booking/localizaciones"
            : $"api/v2/booking/localizaciones?{string.Join("&", query)}";

        return GetBookingAsync<BookingLocalizacionesListaDataDto>(
            RentixHttpClientNames.Localizaciones,
            path,
            cancellationToken);
    }

    public Task<DownstreamResult<BookingLocalizacionDetalleDataDto>> ObtenerAsync(
        int idLocalizacion,
        CancellationToken cancellationToken = default) =>
        GetBookingAsync<BookingLocalizacionDetalleDataDto>(
            RentixHttpClientNames.Localizaciones,
            $"api/v2/booking/localizaciones/{idLocalizacion}",
            cancellationToken);
}
