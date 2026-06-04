using Rentix.Catalogo.Business.DTOs.Booking;

namespace Rentix.Catalogo.Business.Interfaces;

public sealed record BookingVehiculosBusquedaParametro(
    int IdLocalizacion,
    string? FechaRecogidaRaw,
    string? FechaDevolucionRaw,
    string? NombreCategoria,
    string? NombreMarca,
    string? Transmision,
    string? Sort,
    int Page,
    int Limit);

public interface IBookingCatalogoService
{
    /// <summary>E1. <c>disponibilidad.disponible</c> = catálogo; calendario real → E3 (Reservas).</summary>
    Task<BookingVehiculosListaDataDto> BuscarVehiculosAsync(
        BookingVehiculosBusquedaParametro parametros,
        CancellationToken cancellationToken = default);

    Task<BookingVehiculoDetalleDataDto> ObtenerVehiculoDetalleAsync(int idVehiculo, CancellationToken cancellationToken = default);

    Task<BookingCategoriasListaDataDto> ListarCategoriasAsync(int page, int limit, CancellationToken cancellationToken = default);

    Task<BookingExtrasListaDataDto> ListarExtrasAsync(int page, int limit, CancellationToken cancellationToken = default);
}
