using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Localizaciones.API.Constants;
using Rentix.Localizaciones.API.Models.Common;
using Rentix.Localizaciones.Business.Common;
using Rentix.Localizaciones.Business.DTOs.Pais;
using Rentix.Localizaciones.Business.Exceptions;
using Rentix.Localizaciones.Business.Interfaces;

namespace Rentix.Localizaciones.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Route("api/v{version:apiVersion}/interno/paises")]
public class PaisController : ControllerBase
{
    private readonly IPaisService _paisService;

    public PaisController(IPaisService paisService) => _paisService = paisService;

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PaisResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<PaisResponse>>>> Listar(
        [FromQuery] bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _paisService.ListarPaisesAsync(soloActivos, cancellationToken);
        return Ok(ApiResponse<IEnumerable<PaisResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<PaisResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PaisResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _paisService.ObtenerPorIdAsync(id, cancellationToken);
        if (response is null)
            throw new NotFoundException($"País con ID {id} no encontrado.");
        return Ok(ApiResponse<PaisResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [Authorize(Roles = RolesAplicacion.AdminCsv)]
    [ProducesResponseType(typeof(ApiResponse<PaisResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PaisResponse>>> Crear([FromBody] CrearPaisRequest request, CancellationToken cancellationToken)
    {
        var response = await _paisService.CrearPaisAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdPais, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<PaisResponse>.SuccessResponse(response, "Pais creado exitosamente"));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar([FromRoute] int id, [FromBody] ActualizarPaisRequest request, CancellationToken cancellationToken)
    {
        request.IdPais = id;
        var response = await _paisService.ActualizarPaisAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar(
        [FromRoute] int id,
        [FromQuery] bool forzar = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _paisService.InactivarPaisAsync(id, forzar, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
