using Asp.Versioning;
using MicroservicioAutosDataAccess.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Conductor;
using MicroservicioAutosBusiness.Interfaces;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
    [Route("api/v{version:apiVersion}/conductores")]
    public class ConductorController : ControllerBase
    {
        private readonly IConductorService _conductorService;

        public ConductorController(IConductorService conductorService)
        {
            _conductorService = conductorService;
        }

        /// <param name="soloActivos">Solo conductores ACT.</param>
        /// <param name="inactivosAlFinal">Si es false y no es solo activos, orden solo por apellido/nombre.</param>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ConductorResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ConductorResponse>>>> Listar(
            [FromQuery] bool soloActivos = false,
            [FromQuery] bool inactivosAlFinal = true,
            CancellationToken cancellationToken = default)
        {
            var response = await _conductorService.ListarConductoresAsync(soloActivos, inactivosAlFinal, cancellationToken);
            return Ok(ApiResponse<IEnumerable<ConductorResponse>>.SuccessResponse(response));
        }

        [HttpGet("consulta")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ConductorResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<ConductorResponse>>>> Consulta(
            [FromQuery] ConductorFiltroRequest filtro,
            CancellationToken cancellationToken = default)
        {
            var response = await _conductorService.BuscarConductoresAsync(filtro, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<ConductorResponse>>.SuccessResponse(response));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ConductorResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ConductorResponse?>>> ObtenerPorId(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var response = await _conductorService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<ConductorResponse?>.SuccessResponse(response));
        }

        /// <remarks>Requiere rol Admin o Vendedor. Licencia vencida: se registra el conductor y se devuelve advertencia en <see cref="ConductorResponse.Advertencias"/>.</remarks>
        [HttpPost]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
        [ProducesResponseType(typeof(ApiResponse<ConductorResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<ConductorResponse>>> Crear(
            [FromBody] CrearConductorRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _conductorService.CrearConductorAsync(request, cancellationToken);
            var msg = response.Advertencias.Count > 0 ? "Conductor creado con advertencias." : "Conductor creado exitosamente";
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdConductor, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<ConductorResponse>.SuccessResponse(response, msg));
        }

        /// <remarks>Requiere rol Admin o Vendedor. No se modifica tipo ni número de identificación (ni código interno) por API.</remarks>
        [HttpPut("{id:int}")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
        [ProducesResponseType(typeof(ApiResponse<ConductorResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ConductorResponse>>> Actualizar(
            [FromRoute] int id,
            [FromBody] ActualizarConductorRequest request,
            CancellationToken cancellationToken)
        {
            request.IdConductor = id;
            var response = await _conductorService.ActualizarConductorAsync(request, cancellationToken);
            return Ok(ApiResponse<ConductorResponse>.SuccessResponse(response, response.Advertencias.Count > 0
                ? "Conductor actualizado con advertencias."
                : "Conductor actualizado exitosamente."));
        }

        [HttpPost("buscar")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ConductorResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<ConductorResponse>>>> Buscar(
            [FromBody] ConductorFiltroRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _conductorService.BuscarConductoresAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<ConductorResponse>>.SuccessResponse(response));
        }

        [HttpPost("{id:int}/inactivar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _conductorService.InactivarConductorAsync(id, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
