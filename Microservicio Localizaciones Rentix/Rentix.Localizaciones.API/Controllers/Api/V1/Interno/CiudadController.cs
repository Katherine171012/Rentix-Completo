using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Localizaciones.API.Constants;
using Rentix.Localizaciones.API.Models.Common;
using Rentix.Localizaciones.Business.Common;
using Rentix.Localizaciones.Business.DTOs.Ciudad;
using Rentix.Localizaciones.Business.Interfaces;

namespace Rentix.Localizaciones.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Route("api/v{version:apiVersion}/interno/ciudades")]
public class CiudadController : ControllerBase
{
    private readonly ICiudadService _ciudadService;

    public CiudadController(ICiudadService ciudadService) => _ciudadService = ciudadService;

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CiudadResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CiudadResponse>>>> Listar(
        [FromQuery] bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _ciudadService.ListarCiudadesAsync(soloActivos, cancellationToken);
        return Ok(ApiResponse<IEnumerable<CiudadResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("pais/{idPais:int}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CiudadResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CiudadResponse>>>> ListarPorPais(
        [FromRoute] int idPais,
        [FromQuery] bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _ciudadService.ListarCiudadesPorPaisAsync(idPais, soloActivos, cancellationToken);
        return Ok(ApiResponse<IEnumerable<CiudadResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CiudadResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CiudadResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _ciudadService.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<CiudadResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CiudadResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CiudadResponse>>> Crear([FromBody] CrearCiudadRequest request, CancellationToken cancellationToken)
    {
        var response = await _ciudadService.CrearCiudadAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdCiudad, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<CiudadResponse>.SuccessResponse(response, "Ciudad creada exitosamente"));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar([FromRoute] int id, [FromBody] ActualizarCiudadRequest request, CancellationToken cancellationToken)
    {
        request.IdCiudad = id;
        var response = await _ciudadService.ActualizarCiudadAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [AllowAnonymous]
    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<CiudadResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<BusinessPagedResult<CiudadResponse>>>> Buscar([FromBody] CiudadFiltroRequest request, CancellationToken cancellationToken)
    {
        var response = await _ciudadService.BuscarCiudadesAsync(request, cancellationToken);
        return Ok(ApiResponse<BusinessPagedResult<CiudadResponse>>.SuccessResponse(response));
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
        var response = await _ciudadService.InactivarCiudadAsync(id, forzar, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
