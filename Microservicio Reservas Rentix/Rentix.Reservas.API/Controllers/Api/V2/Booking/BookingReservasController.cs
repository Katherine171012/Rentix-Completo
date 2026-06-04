using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Reservas.API.Constants;
using Rentix.Reservas.Business.DTOs.Booking;
using Rentix.Reservas.Business.DTOs.Booking.Common;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Interfaces;

namespace Rentix.Reservas.API.Controllers.Api.V2.Booking;

/// <summary>
/// Booking V2 — reservas (E3, E8, E9). E3: disponibilidad real en calendario (solape de reservas).
/// E1 (Catálogo) solo devuelve candidatos; E3 es obligatorio antes de E8. Autenticación: Bearer (contrato V2).
/// </summary>
[ApiController]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Tags("Booking — Reservas")]
[Route("api/v2/booking/reservas")]
public class BookingReservasController : ControllerBase
{
    private readonly IBookingReservaService _booking;

    public BookingReservasController(IBookingReservaService booking) => _booking = booking;

    [HttpGet("{idVehiculo:int}/disponibilidad")]
    [ProducesResponseType(typeof(BookingApiResponse<BookingDisponibilidadDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingApiResponse<BookingDisponibilidadDataDto>>> Disponibilidad(
        [FromRoute] int idVehiculo,
        [FromQuery] string fechaRecogida,
        [FromQuery] string fechaDevolucion,
        [FromQuery] int idLocalizacion,
        CancellationToken cancellationToken)
    {
        try
        {
            var data = await _booking.VerificarDisponibilidadAsync(
                idVehiculo, idLocalizacion, fechaRecogida, fechaDevolucion, cancellationToken);
            return Ok(BookingApiResponse<BookingDisponibilidadDataDto>.Ok(data));
        }
        catch (BookingValidationException ex)
        {
            if (ex.EsFechasInvalidas)
            {
                return UnprocessableEntity(new BookingApiErrorResponse
                {
                    Status = StatusCodes.Status422UnprocessableEntity,
                    Mensaje = ex.Message
                });
            }

            return BadRequest(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Mensaje = ex.Message
            });
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookingApiResponse<BookingCrearReservaDataDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingApiResponse<BookingCrearReservaDataDto>>> Crear(
        [FromBody] BookingCrearReservaRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var data = await _booking.CrearReservaBookingAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new BookingApiResponse<BookingCrearReservaDataDto>
            {
                Status = StatusCodes.Status201Created,
                Mensaje = "Reserva creada exitosamente",
                Data = data
            });
        }
        catch (ConflictException ex)
        {
            return Conflict(new BookingApiErrorResponse { Status = StatusCodes.Status409Conflict, Mensaje = ex.Message });
        }
        catch (ValidationException ex) when (ex.Message.Contains("validación de negocio", StringComparison.OrdinalIgnoreCase))
        {
            return UnprocessableEntity(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Mensaje = ex.Message
            });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new BookingApiErrorResponse { Status = StatusCodes.Status400BadRequest, Mensaje = ex.Message });
        }
        catch (BusinessException ex)
        {
            return BadRequest(new BookingApiErrorResponse { Status = StatusCodes.Status400BadRequest, Mensaje = ex.Message });
        }
    }

    [HttpGet("{codigoReserva}")]
    [ProducesResponseType(typeof(BookingApiResponse<BookingConsultaReservaDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingApiResponse<BookingConsultaReservaDataDto>>> Consultar(
        [FromRoute] string codigoReserva,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(codigoReserva))
        {
            return NotFound(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status404NotFound,
                Mensaje = "Reserva no encontrada"
            });
        }

        var data = await _booking.ObtenerPorCodigoAsync(codigoReserva, cancellationToken);
        if (data is null)
        {
            return NotFound(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status404NotFound,
                Mensaje = "Reserva no encontrada"
            });
        }

        return Ok(BookingApiResponse<BookingConsultaReservaDataDto>.Ok(data));
    }
}
