using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Catalogo.API.Constants;
using Rentix.Catalogo.API.Models.Common;
using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.CategoriaVehiculo;
using Rentix.Catalogo.Business.Interfaces;

namespace Rentix.Catalogo.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Route("api/v{version:apiVersion}/interno/categorias-vehiculo")]
public class CategoriaVehiculoInternoController : ControllerBase
{
    private readonly ICategoriaVehiculoService _service;

    public CategoriaVehiculoInternoController(ICategoriaVehiculoService service) => _service = service;

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoriaVehiculoResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CategoriaVehiculoResponse>>>> Listar(
        [FromQuery] bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.ListarCategoriasAsync(soloActivos, cancellationToken);
        return Ok(ApiResponse<IEnumerable<CategoriaVehiculoResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaVehiculoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CategoriaVehiculoResponse?>>> ObtenerPorId(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<CategoriaVehiculoResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CategoriaVehiculoResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<CategoriaVehiculoResponse>>> Crear(
        [FromBody] CrearCategoriaVehiculoRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.CrearCategoriaAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdCategoria, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<CategoriaVehiculoResponse>.SuccessResponse(response, "Categoria de vehiculo creada exitosamente"));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarCategoriaVehiculoRequest request,
        CancellationToken cancellationToken)
    {
        request.IdCategoria = id;
        var response = await _service.ActualizarCategoriaAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar(
        [FromRoute] int id,
        [FromQuery] bool forzar = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.InactivarCategoriaAsync(id, forzar, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
