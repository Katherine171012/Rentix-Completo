using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Seguridad.API.Models.Common;
using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Auditoria;
using Rentix.Seguridad.Business.Interfaces;
using Rentix.Seguridad.DataAccess.Constants;

namespace Rentix.Seguridad.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminCsv)]
[Route("api/v{version:apiVersion}/interno/auditorias")]
public class AuditoriaController : ControllerBase
{
    private readonly IAuditoriaService _service;

    public AuditoriaController(IAuditoriaService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AuditoriaResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<AuditoriaResponse>>>> Listar(CancellationToken cancellationToken)
    {
        var response = await _service.ListarAuditoriasAsync(cancellationToken);
        return Ok(ApiResponse<IEnumerable<AuditoriaResponse>>.SuccessResponse(response));
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<AuditoriaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<AuditoriaResponse?>>> ObtenerPorId([FromRoute] long id, CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<AuditoriaResponse?>.SuccessResponse(response));
    }

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<AuditoriaResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BusinessPagedResult<AuditoriaResponse>>>> Buscar(
        [FromBody] AuditoriaFiltroRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.BuscarAuditoriasAsync(request, cancellationToken);
        return Ok(ApiResponse<BusinessPagedResult<AuditoriaResponse>>.SuccessResponse(response));
    }
}
