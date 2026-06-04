using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Reservas.API.Constants;
using Rentix.Reservas.API.Models.Common;
using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.Business.Interfaces;

namespace Rentix.Reservas.API.Controllers.Api.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
[Route("api/v{version:apiVersion}/reservas-conductores")]
public class ReservaConductorController : ControllerBase
{
    private readonly IReservaConductorService _service;

    public ReservaConductorController(IReservaConductorService service) => _service = service;

    [HttpPost("asignar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Asignar(
        [FromBody] AsignarReservaConductorRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.AsignarConductorAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("quitar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Quitar(
        [FromQuery] int idReservaXConductor,
        CancellationToken cancellationToken)
    {
        var response = await _service.QuitarConductorAsync(idReservaXConductor, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaConductorResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReservaConductorResponse>>>> Listar(
        [FromQuery] int idReserva,
        CancellationToken cancellationToken)
    {
        var response = await _service.ListarConductoresPorReservaAsync(idReserva, cancellationToken);
        return Ok(ApiResponse<IEnumerable<ReservaConductorResponse>>.SuccessResponse(response));
    }
}
