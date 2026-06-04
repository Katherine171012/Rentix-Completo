using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Catalogo.API.Constants;
using Rentix.Catalogo.API.Models.Common;
using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.MarcaVehiculo;
using Rentix.Catalogo.Business.Interfaces;

namespace Rentix.Catalogo.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Route("api/v{version:apiVersion}/interno/marcas-vehiculo")]
public class MarcaVehiculoInternoController : ControllerBase
{
    private readonly IMarcaVehiculoService _service;

    public MarcaVehiculoInternoController(IMarcaVehiculoService service) => _service = service;

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<MarcaVehiculoResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<MarcaVehiculoResponse>>>> Listar(
        [FromQuery] bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.ListarMarcasAsync(soloActivos, cancellationToken);
        return Ok(ApiResponse<IEnumerable<MarcaVehiculoResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<MarcaVehiculoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MarcaVehiculoResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<MarcaVehiculoResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<MarcaVehiculoResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<MarcaVehiculoResponse>>> Crear(
        [FromBody] CrearMarcaVehiculoRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.CrearMarcaAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdMarca, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<MarcaVehiculoResponse>.SuccessResponse(response, "Marca de vehiculo creada exitosamente"));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarMarcaVehiculoRequest request,
        CancellationToken cancellationToken)
    {
        request.IdMarca = id;
        var response = await _service.ActualizarMarcaAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar(
        [FromRoute] int id,
        [FromQuery] bool forzar = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.InactivarMarcaAsync(id, forzar, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
