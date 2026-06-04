using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Auditoria;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminCsv)]
    [Route("api/v{version:apiVersion}/auditorias")]
    public class AuditoriaController : ControllerBase
    {
        private readonly IAuditoriaService _auditoriaService;

        public AuditoriaController(IAuditoriaService auditoriaService)
        {
            _auditoriaService = auditoriaService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AuditoriaResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<AuditoriaResponse>>>> Listar(CancellationToken cancellationToken)
        {
            var response = await _auditoriaService.ListarAuditoriasAsync(cancellationToken);
            return Ok(ApiResponse<IEnumerable<AuditoriaResponse>>.SuccessResponse(response));
        }

        [HttpGet("{id:long}")]
        [ProducesResponseType(typeof(ApiResponse<AuditoriaResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<AuditoriaResponse?>>> ObtenerPorId([FromRoute] long id, CancellationToken cancellationToken)
        {
            var response = await _auditoriaService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<AuditoriaResponse?>.SuccessResponse(response));
        }

        [HttpPost("buscar")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<AuditoriaResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<AuditoriaResponse>>>> Buscar([FromBody] AuditoriaFiltroRequest request, CancellationToken cancellationToken)
        {
            var response = await _auditoriaService.BuscarAuditoriasAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<AuditoriaResponse>>.SuccessResponse(response));
        }
    }
}
