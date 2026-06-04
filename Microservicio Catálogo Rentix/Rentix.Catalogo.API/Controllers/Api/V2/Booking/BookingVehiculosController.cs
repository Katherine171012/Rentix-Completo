using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Catalogo.API.Constants;
using Rentix.Catalogo.API.Helpers;
using Rentix.Catalogo.API.Models.Booking;
using Rentix.Catalogo.Business.DTOs.Booking;
using Rentix.Catalogo.Business.Interfaces;

namespace Rentix.Catalogo.API.Controllers.Api.V2.Booking;

/// <summary>
/// Booking V2 — vehículos (E1, E2). E1: <c>disponible</c> es elegibilidad de catálogo; confirmar calendario con E3 (Reservas) antes de E8.
/// Autenticación: Bearer (contrato V2).
/// </summary>
[ApiController]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Tags("Booking — Catálogo")]
[Route("api/v2/booking/vehiculos")]
public class BookingVehiculosController : ControllerBase
{
    private readonly IBookingCatalogoService _booking;

    public BookingVehiculosController(IBookingCatalogoService booking) => _booking = booking;

    [HttpGet]
    [ProducesResponseType(typeof(BookingApiEnvelope<BookingVehiculosListaDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingApiEnvelope<BookingVehiculosListaDataDto>>> Buscar(
        [FromQuery] int idLocalizacion,
        [FromQuery] string? fechaRecogida,
        [FromQuery] string? fechaDevolucion,
        [FromQuery] string? nombreCategoria,
        [FromQuery] string? nombreMarca,
        [FromQuery] string? transmision,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 0,
        CancellationToken cancellationToken = default)
    {
        var data = await _booking.BuscarVehiculosAsync(
            new BookingVehiculosBusquedaParametro(
                idLocalizacion,
                fechaRecogida,
                fechaDevolucion,
                nombreCategoria,
                nombreMarca,
                transmision,
                sort,
                page,
                limit),
            cancellationToken);

        var path = $"{BookingContractPaths.Base}/vehiculos";
        data.Links = BookingHateoasHelper.BuildPagedCollectionLinks(
            path,
            Request.Query,
            data.Paginacion.PaginaActual,
            data.Paginacion.ElementosPorPagina,
            data.Paginacion.TotalPaginas);

        return Ok(new BookingApiEnvelope<BookingVehiculosListaDataDto>
        {
            Status = StatusCodes.Status200OK,
            Mensaje = "Operación exitosa",
            Data = data
        });
    }

    [HttpGet("{idVehiculo:int}")]
    [ProducesResponseType(typeof(BookingApiEnvelope<BookingVehiculoDetalleDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingApiEnvelope<BookingVehiculoDetalleDataDto>>> Detalle(
        [FromRoute] int idVehiculo,
        CancellationToken cancellationToken = default)
    {
        var data = await _booking.ObtenerVehiculoDetalleAsync(idVehiculo, cancellationToken);
        return Ok(new BookingApiEnvelope<BookingVehiculoDetalleDataDto>
        {
            Status = StatusCodes.Status200OK,
            Mensaje = "Operación exitosa",
            Data = data
        });
    }
}
