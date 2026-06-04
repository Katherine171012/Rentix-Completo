using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Catalogo.API.Constants;
using Rentix.Catalogo.API.Models.Common;
using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.Vehiculo;
using Rentix.Catalogo.Business.Interfaces;

namespace Rentix.Catalogo.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/interno/vehiculos")]
public class VehiculoInternoController : ControllerBase
{
    private readonly IVehiculoService _service;

    public VehiculoInternoController(IVehiculoService service) => _service = service;

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehiculoResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<VehiculoResponse>>>> Listar(
        [FromQuery] bool soloActivos = false,
        [FromQuery] bool inactivosAlFinal = true,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.ListarVehiculosAsync(soloActivos, inactivosAlFinal, cancellationToken);
        return Ok(ApiResponse<IEnumerable<VehiculoResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("consulta")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<VehiculoResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BusinessPagedResult<VehiculoResponse>>>> Consulta(
        [FromQuery] VehiculoFiltroRequest filtro,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.BuscarVehiculosAsync(filtro, cancellationToken);
        return Ok(ApiResponse<BusinessPagedResult<VehiculoResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("catalogo")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehiculoResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<VehiculoResponse>>>> Catalogo(CancellationToken cancellationToken = default)
    {
        var response = await _service.ListarVehiculosAsync(true, true, cancellationToken);
        return Ok(ApiResponse<IEnumerable<VehiculoResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<VehiculoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<VehiculoResponse>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<VehiculoResponse>.SuccessResponse(response));
    }

    [HttpPost]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<VehiculoResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<VehiculoResponse>>> Crear(
        [FromBody] CrearVehiculoRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.CrearVehiculoAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdVehiculo, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<VehiculoResponse>.SuccessResponse(response, "Vehiculo creado exitosamente"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarVehiculoRequest request,
        [FromQuery] bool forzarCambioLocalizacion = false,
        CancellationToken cancellationToken = default)
    {
        request.IdVehiculo = id;
        var response = await _service.ActualizarVehiculoAsync(request, forzarCambioLocalizacion, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [AllowAnonymous]
    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<VehiculoResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BusinessPagedResult<VehiculoResponse>>>> Buscar(
        [FromBody] VehiculoFiltroRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.BuscarVehiculosAsync(request, cancellationToken);
        return Ok(ApiResponse<BusinessPagedResult<VehiculoResponse>>.SuccessResponse(response));
    }

    [HttpPost("{id:int}/inactivar")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.InactivarVehiculoAsync(id, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/activar")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Activar([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ActivarVehiculoAsync(id, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
