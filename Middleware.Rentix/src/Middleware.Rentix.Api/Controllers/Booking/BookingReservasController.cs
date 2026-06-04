using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Api.Helpers;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Orchestrators;

namespace Middleware.Rentix.Api.Controllers.Booking;

[ApiController]
[AllowAnonymous]
[Tags("Booking — Reservas")]
[Route("api/v2/booking/reservas")]
public class BookingReservasController : ControllerBase
{
    private readonly IBookingReservasOrchestrator _orchestrator;

    public BookingReservasController(IBookingReservasOrchestrator orchestrator) => _orchestrator = orchestrator;

    [HttpGet("{idVehiculo:int}/disponibilidad")]
    [ProducesResponseType(typeof(BookingApiEnvelope<BookingDisponibilidadDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Disponibilidad(
        [FromRoute] int idVehiculo,
        [FromQuery] string fechaRecogida,
        [FromQuery] string fechaDevolucion,
        [FromQuery] int idLocalizacion,
        CancellationToken cancellationToken = default)
    {
        var result = await _orchestrator.VerificarDisponibilidadAsync(
            idVehiculo, idLocalizacion, fechaRecogida, fechaDevolucion, cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookingApiEnvelope<BookingCrearReservaDataDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Crear(
        [FromBody] BookingCrearReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var result = await _orchestrator.CrearReservaAsync(request, cancellationToken);
        return this.ToCreatedActionResult(result);
    }

    [HttpGet("{codigoReserva}")]
    [ProducesResponseType(typeof(BookingApiEnvelope<BookingConsultaReservaDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Consultar([FromRoute] string codigoReserva, CancellationToken cancellationToken = default)
    {
        var result = await _orchestrator.ConsultarReservaAsync(codigoReserva, cancellationToken);
        return this.ToActionResult(result);
    }
}
