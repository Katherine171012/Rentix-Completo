using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Rol;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminCsv)]
    [Route("api/v{version:apiVersion}/roles")]
    public class RolController : ControllerBase
    {
        private readonly IRolService _rolService;

        public RolController(IRolService rolService)
        {
            _rolService = rolService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<RolResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<RolResponse>>>> Listar(CancellationToken cancellationToken)
        {
            var response = await _rolService.ListarRolesAsync(cancellationToken);
            return Ok(ApiResponse<IEnumerable<RolResponse>>.SuccessResponse(response));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<RolResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<RolResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _rolService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<RolResponse?>.SuccessResponse(response));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<RolResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<RolResponse>>> Crear([FromBody] CrearRolRequest request, CancellationToken cancellationToken)
        {
            var response = await _rolService.CrearRolAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdRol, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<RolResponse>.SuccessResponse(response, "Rol creado exitosamente"));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar([FromRoute] int id, [FromBody] ActualizarRolRequest request, CancellationToken cancellationToken)
        {
            request.IdRol = id;
            var response = await _rolService.ActualizarRolAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/inactivar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _rolService.InactivarRolAsync(id, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
