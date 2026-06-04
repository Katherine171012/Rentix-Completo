using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Clients.Http;
using Middleware.Rentix.Business.Validation;

namespace Middleware.Rentix.Business.Orchestrators;

public sealed class BookingVehiculosOrchestrator : IBookingVehiculosOrchestrator
{
    private readonly ICatalogoBookingRestClient _catalogo;
    private readonly IReservasBookingRestClient _reservas;

    public BookingVehiculosOrchestrator(
        ICatalogoBookingRestClient catalogo,
        IReservasBookingRestClient reservas)
    {
        _catalogo = catalogo;
        _reservas = reservas;
    }

    public async Task<DownstreamResult<BookingVehiculosListaDataDto>> BuscarConDisponibilidadRealAsync(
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
        cancellationToken.ThrowIfCancellationRequested();

        if (!string.IsNullOrWhiteSpace(fechaRecogida) && !string.IsNullOrWhiteSpace(fechaDevolucion))
            BookingFechaValidator.ValidarRangoRecogidaDevolucion(fechaRecogida, fechaDevolucion);

        var catalogo = await _catalogo.BuscarVehiculosAsync(
            idLocalizacion, fechaRecogida, fechaDevolucion, nombreCategoria, nombreMarca, transmision, sort, page, limit, cancellationToken);

        if (!catalogo.IsSuccess || catalogo.Data is null)
            return catalogo;

        if (string.IsNullOrWhiteSpace(fechaRecogida) || string.IsNullOrWhiteSpace(fechaDevolucion))
            return catalogo;

        var tareas = catalogo.Data.Vehiculos.Select(vehiculo =>
            EnriquecerDisponibilidadAsync(vehiculo, idLocalizacion, fechaRecogida, fechaDevolucion, cancellationToken));

        await Task.WhenAll(tareas);
        return catalogo;
    }

    public Task<DownstreamResult<BookingVehiculoDetalleDataDto>> ObtenerDetalleAsync(
        int idVehiculo,
        CancellationToken cancellationToken = default) =>
        _catalogo.ObtenerVehiculoAsync(idVehiculo, cancellationToken);

    private async Task EnriquecerDisponibilidadAsync(
        BookingVehiculoListaItemDto vehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken)
    {
        var disp = await _reservas.VerificarDisponibilidadAsync(
            vehiculo.IdVehiculo,
            idLocalizacion,
            fechaRecogida,
            fechaDevolucion,
            cancellationToken);

        if (disp.IsSuccess && disp.Data?.Disponibilidad is not null)
        {
            vehiculo.Disponibilidad.Disponible = disp.Data.Disponibilidad.Disponible;
            vehiculo.Disponibilidad.FechaRecogida = disp.Data.Disponibilidad.FechaRecogida;
            vehiculo.Disponibilidad.FechaDevolucion = disp.Data.Disponibilidad.FechaDevolucion;
        }
        else
        {
            vehiculo.Disponibilidad.Disponible = false;
        }
    }
}
