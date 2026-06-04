using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Catalogo.API.Constants;
using Rentix.Catalogo.API.Models.Common;
using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.Extra;
using Rentix.Catalogo.Business.Interfaces;

namespace Rentix.Catalogo.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
[Route("api/v{version:apiVersion}/interno/extras")]
public class ExtraInternoController : ControllerBase
{
    private readonly IExtraService _service;

    public ExtraInternoController(IExtraService service) => _service = service;

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ExtraResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ExtraResponse>>>> Listar(
        [FromQuery] bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.ListarExtrasAsync(soloActivos, cancellationToken);
        return Ok(ApiResponse<IEnumerable<ExtraResponse>>.SuccessResponse(response));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ExtraResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ExtraResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<ExtraResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ExtraResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ExtraResponse>>> Crear(
        [FromBody] CrearExtraRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.CrearExtraAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdExtra, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<ExtraResponse>.SuccessResponse(response, "Extra creado exitosamente"));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarExtraRequest request,
        CancellationToken cancellationToken)
    {
        request.IdExtra = id;
        var response = await _service.ActualizarExtraAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.InactivarExtraAsync(id, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
