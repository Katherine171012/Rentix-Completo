using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Api.Helpers;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Orchestrators;

namespace Middleware.Rentix.Api.Controllers.Booking;

[ApiController]
[AllowAnonymous]
[Tags("Booking — Catálogo")]
[Route("api/v2/booking/vehiculos")]
public class BookingVehiculosController : ControllerBase
{
    private readonly IBookingVehiculosOrchestrator _orchestrator;

    public BookingVehiculosController(IBookingVehiculosOrchestrator orchestrator) => _orchestrator = orchestrator;

    [HttpGet]
    [ProducesResponseType(typeof(BookingApiEnvelope<BookingVehiculosListaDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Buscar(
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
        var result = await _orchestrator.BuscarConDisponibilidadRealAsync(
            idLocalizacion, fechaRecogida, fechaDevolucion, nombreCategoria, nombreMarca, transmision, sort, page, limit, cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{idVehiculo:int}")]
    [ProducesResponseType(typeof(BookingApiEnvelope<BookingVehiculoDetalleDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Detalle([FromRoute] int idVehiculo, CancellationToken cancellationToken = default)
    {
        var result = await _orchestrator.ObtenerDetalleAsync(idVehiculo, cancellationToken);
        return this.ToActionResult(result);
    }
}
