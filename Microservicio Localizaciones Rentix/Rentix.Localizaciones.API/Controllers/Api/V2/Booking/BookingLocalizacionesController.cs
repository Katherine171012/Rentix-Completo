using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Localizaciones.API.Constants;
using Rentix.Localizaciones.Business.DTOs.Booking.Common;
using Rentix.Localizaciones.Business.DTOs.Booking.Localizaciones;
using Rentix.Localizaciones.Business.Interfaces;

namespace Rentix.Localizaciones.API.Controllers.Api.V2.Booking;

/// <summary>Booking V2 — localizaciones (E4, E5). Autenticación: Bearer (contrato V2).</summary>
[ApiController]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Route("api/v2/booking/localizaciones")]
public class BookingLocalizacionesController : ControllerBase
{
    private const int DefaultPage = 1;
    private const int DefaultLimit = 20;

    private readonly IBookingLocalizacionService _bookingLocalizacionService;

    public BookingLocalizacionesController(IBookingLocalizacionService bookingLocalizacionService) =>
        _bookingLocalizacionService = bookingLocalizacionService;

    [HttpGet]
    [ProducesResponseType(typeof(BookingApiResponse<BookingLocalizacionesListDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingApiResponse<BookingLocalizacionesListDataDto>>> Listar(
        [FromQuery] int? idCiudad,
        [FromQuery] int? page,
        [FromQuery] int? limit,
        CancellationToken cancellationToken)
    {
        var pageValue = page ?? DefaultPage;
        var limitValue = limit ?? DefaultLimit;

        if (pageValue < 1 || limitValue < 1)
        {
            return BadRequest(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Mensaje = "Parámetros de filtro o paginación inválidos"
            });
        }

        if (idCiudad is < 0)
        {
            return BadRequest(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Mensaje = "Parámetros de filtro o paginación inválidos"
            });
        }

        var data = await _bookingLocalizacionService.ListarParaBookingAsync(
            idCiudad is > 0 ? idCiudad : null,
            pageValue,
            limitValue,
            cancellationToken);

        if (data.Paginacion.TotalElementos == 0)
        {
            return NotFound(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status404NotFound,
                Mensaje = "No se encontraron localizaciones"
            });
        }

        if (data.Localizaciones.Count == 0)
        {
            return BadRequest(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Mensaje = "Parámetros de filtro o paginación inválidos"
            });
        }

        return Ok(BookingApiResponse<BookingLocalizacionesListDataDto>.Ok(data));
    }

    [HttpGet("{idLocalizacion:int}")]
    [ProducesResponseType(typeof(BookingApiResponse<BookingLocalizacionDetailDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingApiResponse<BookingLocalizacionDetailDataDto>>> ObtenerPorId(
        [FromRoute] int idLocalizacion,
        CancellationToken cancellationToken)
    {
        if (idLocalizacion <= 0)
        {
            return BadRequest(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Mensaje = "Parámetro idLocalizacion inválido"
            });
        }

        var data = await _bookingLocalizacionService.ObtenerDetalleParaBookingAsync(idLocalizacion, cancellationToken);
        if (data is null)
        {
            return NotFound(new BookingApiErrorResponse
            {
                Status = StatusCodes.Status404NotFound,
                Mensaje = "Localización no encontrada"
            });
        }

        return Ok(BookingApiResponse<BookingLocalizacionDetailDataDto>.Ok(data));
    }
}
