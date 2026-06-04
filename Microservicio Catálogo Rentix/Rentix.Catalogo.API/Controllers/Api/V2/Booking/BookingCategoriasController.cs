using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Catalogo.API.Constants;
using Rentix.Catalogo.API.Helpers;
using Rentix.Catalogo.API.Models.Booking;
using Rentix.Catalogo.Business.DTOs.Booking;
using Rentix.Catalogo.Business.Interfaces;

namespace Rentix.Catalogo.API.Controllers.Api.V2.Booking;

/// <summary>Booking V2 — categorías (E6). Autenticación: Bearer (contrato V2).</summary>
[ApiController]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Tags("Booking — Catálogo")]
[Route("api/v2/booking/categorias")]
public class BookingCategoriasController : ControllerBase
{
    private readonly IBookingCatalogoService _booking;

    public BookingCategoriasController(IBookingCatalogoService booking) => _booking = booking;

    [HttpGet]
    [ProducesResponseType(typeof(BookingApiEnvelope<BookingCategoriasListaDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BookingApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingApiEnvelope<BookingCategoriasListaDataDto>>> Listar(
        [FromQuery] int page = 1,
        [FromQuery] int limit = 0,
        CancellationToken cancellationToken = default)
    {
        var data = await _booking.ListarCategoriasAsync(page, limit, cancellationToken);
        var path = $"{BookingContractPaths.Base}/categorias";
        data.Links = BookingHateoasHelper.BuildPagedCollectionLinks(
            path,
            Request.Query,
            data.Paginacion.PaginaActual,
            data.Paginacion.ElementosPorPagina,
            data.Paginacion.TotalPaginas);

        return Ok(new BookingApiEnvelope<BookingCategoriasListaDataDto>
        {
            Status = StatusCodes.Status200OK,
            Mensaje = "Operación exitosa",
            Data = data
        });
    }
}
