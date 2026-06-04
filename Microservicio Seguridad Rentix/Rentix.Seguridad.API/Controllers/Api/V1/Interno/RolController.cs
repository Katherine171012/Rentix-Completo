using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Seguridad.API.Models.Common;
using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Rol;
using Rentix.Seguridad.Business.Interfaces;
using Rentix.Seguridad.DataAccess.Constants;

namespace Rentix.Seguridad.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminCsv)]
[Route("api/v{version:apiVersion}/interno/roles")]
public class RolController : ControllerBase
{
    private readonly IRolService _service;

    public RolController(IRolService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<RolResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<RolResponse>>>> Listar(CancellationToken cancellationToken)
    {
        var response = await _service.ListarRolesAsync(cancellationToken);
        return Ok(ApiResponse<IEnumerable<RolResponse>>.SuccessResponse(response));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<RolResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<RolResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<RolResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RolResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<RolResponse>>> Crear([FromBody] CrearRolRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.CrearRolAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdRol, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<RolResponse>.SuccessResponse(response, "Rol creado exitosamente"));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarRolRequest request,
        CancellationToken cancellationToken)
    {
        request.IdRol = id;
        var response = await _service.ActualizarRolAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.InactivarRolAsync(id, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
