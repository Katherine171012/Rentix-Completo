using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Middleware.Rentix.Api.Helpers;

using Middleware.Rentix.Business.Booking.Common;

using Middleware.Rentix.Business.Booking.Dtos;

using Middleware.Rentix.Business.Orchestrators;



namespace Middleware.Rentix.Api.Controllers.Booking;



[ApiController]

[AllowAnonymous]

[Route("api/v2/booking/localizaciones")]

public class BookingLocalizacionesController : ControllerBase

{

    private readonly IBookingLocalizacionesProxyOrchestrator _orchestrator;



    public BookingLocalizacionesController(IBookingLocalizacionesProxyOrchestrator orchestrator) =>

        _orchestrator = orchestrator;



    [HttpGet]

    [ProducesResponseType(typeof(BookingApiEnvelope<BookingLocalizacionesListaDataDto>), StatusCodes.Status200OK)]

    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]

    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]

    public async Task<ActionResult> Listar(

        [FromQuery] int? idCiudad,

        [FromQuery] int? page,

        [FromQuery] int? limit,

        CancellationToken cancellationToken = default)

    {

        var result = await _orchestrator.ListarAsync(idCiudad, page, limit, cancellationToken);

        return this.ToActionResult(result);

    }



    [HttpGet("{idLocalizacion:int}")]

    [ProducesResponseType(typeof(BookingApiEnvelope<BookingLocalizacionDetalleDataDto>), StatusCodes.Status200OK)]

    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]

    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status404NotFound)]

    public async Task<ActionResult> ObtenerPorId(

        [FromRoute] int idLocalizacion,

        CancellationToken cancellationToken = default)

    {

        var result = await _orchestrator.ObtenerAsync(idLocalizacion, cancellationToken);

        return this.ToActionResult(result);

    }

}

