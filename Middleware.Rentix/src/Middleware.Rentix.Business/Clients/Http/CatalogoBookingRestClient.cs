using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Business.Clients.Http;

public sealed class CatalogoBookingRestClient : RentixHttpClientBase, ICatalogoBookingRestClient
{
    public CatalogoBookingRestClient(
        IHttpClientFactory httpClientFactory,
        IOptions<RentixServicesOptions> options,
        ILogger<CatalogoBookingRestClient> logger)
        : base(httpClientFactory, options, logger)
    {
    }

    public Task<DownstreamResult<BookingVehiculosListaDataDto>> BuscarVehiculosAsync(
        int idLocalizacion,
        string? fechaRecogida,
        string? fechaDevolucion,
        string? nombreCategoria,
        string? nombreMarca,
        string? transmision,
        string? sort,
        int page,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string> { $"idLocalizacion={idLocalizacion}", $"page={page}" };
        if (!string.IsNullOrWhiteSpace(fechaRecogida)) query.Add($"fechaRecogida={Uri.EscapeDataString(fechaRecogida)}");
        if (!string.IsNullOrWhiteSpace(fechaDevolucion)) query.Add($"fechaDevolucion={Uri.EscapeDataString(fechaDevolucion)}");
        if (!string.IsNullOrWhiteSpace(nombreCategoria)) query.Add($"nombreCategoria={Uri.EscapeDataString(nombreCategoria)}");
        if (!string.IsNullOrWhiteSpace(nombreMarca)) query.Add($"nombreMarca={Uri.EscapeDataString(nombreMarca)}");
        if (!string.IsNullOrWhiteSpace(transmision)) query.Add($"transmision={Uri.EscapeDataString(transmision)}");
        if (!string.IsNullOrWhiteSpace(sort)) query.Add($"sort={Uri.EscapeDataString(sort)}");
        query.Add($"limit={limit}");

        return GetBookingAsync<BookingVehiculosListaDataDto>(
            RentixHttpClientNames.Catalogo,
            $"api/v2/booking/vehiculos?{string.Join("&", query)}",
            cancellationToken);
    }

    public Task<DownstreamResult<BookingVehiculoDetalleDataDto>> ObtenerVehiculoAsync(
        int idVehiculo,
        CancellationToken cancellationToken = default) =>
        GetBookingAsync<BookingVehiculoDetalleDataDto>(
            RentixHttpClientNames.Catalogo,
            $"api/v2/booking/vehiculos/{idVehiculo}",
            cancellationToken);

    public Task<DownstreamResult<BookingCategoriasListaDataDto>> ListarCategoriasAsync(
        int page,
        int limit,
        CancellationToken cancellationToken = default) =>
        GetBookingAsync<BookingCategoriasListaDataDto>(
            RentixHttpClientNames.Catalogo,
            $"api/v2/booking/categorias?page={page}&limit={limit}",
            cancellationToken);

    public Task<DownstreamResult<BookingExtrasListaDataDto>> ListarExtrasAsync(
        int page,
        int limit,
        CancellationToken cancellationToken = default) =>
        GetBookingAsync<BookingExtrasListaDataDto>(
            RentixHttpClientNames.Catalogo,
            $"api/v2/booking/extras?page={page}&limit={limit}",
            cancellationToken);
}
