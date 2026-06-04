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

[Route("api/v2/booking/categorias")]

public class BookingCategoriasController : ControllerBase

{

    private readonly IBookingCatalogoProxyOrchestrator _orchestrator;



    public BookingCategoriasController(IBookingCatalogoProxyOrchestrator orchestrator) => _orchestrator = orchestrator;



    [HttpGet]

    [ProducesResponseType(typeof(BookingApiEnvelope<BookingCategoriasListaDataDto>), StatusCodes.Status200OK)]

    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]

    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]

    public async Task<ActionResult> Listar(

        [FromQuery] int page = 1,

        [FromQuery] int limit = 0,

        CancellationToken cancellationToken = default)

    {

        var result = await _orchestrator.ListarCategoriasAsync(page, limit, cancellationToken);

        return this.ToActionResult(result);

    }

}

