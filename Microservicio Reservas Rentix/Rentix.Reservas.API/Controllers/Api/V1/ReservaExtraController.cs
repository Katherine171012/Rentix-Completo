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
[Route("api/v{version:apiVersion}/reservas-extras")]
public class ReservaExtraController : ControllerBase
{
    private readonly IReservaExtraService _service;

    public ReservaExtraController(IReservaExtraService service) => _service = service;

    [HttpPost("agregar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Agregar(
        [FromBody] AgregarReservaExtraRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.AgregarExtraAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("quitar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Quitar(
        [FromQuery] int idReservaXExtra,
        CancellationToken cancellationToken)
    {
        var response = await _service.QuitarExtraAsync(idReservaXExtra, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaExtraResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReservaExtraResponse>>>> Listar(
        [FromQuery] int idReserva,
        CancellationToken cancellationToken)
    {
        var response = await _service.ListarExtrasPorReservaAsync(idReserva, cancellationToken);
        return Ok(ApiResponse<IEnumerable<ReservaExtraResponse>>.SuccessResponse(response));
    }
}
