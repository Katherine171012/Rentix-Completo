using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Localizacion;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [Route("api/v{version:apiVersion}/localizaciones")]
    public class LocalizacionController : ControllerBase
    {
        private readonly ILocalizacionService _localizacionService;

        public LocalizacionController(ILocalizacionService localizacionService)
        {
            _localizacionService = localizacionService;
        }

        /// <param name="soloActivos">true = solo ACT (selectores commerce / flujo reserva); false = administración.</param>
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<LocalizacionResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<LocalizacionResponse>>>> Listar(
            [FromQuery] bool soloActivos = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _localizacionService.ListarLocalizacionesAsync(soloActivos, cancellationToken);
            return Ok(ApiResponse<IEnumerable<LocalizacionResponse>>.SuccessResponse(response));
        }

        /// <summary>Consulta paginada por query string.</summary>
        [AllowAnonymous]
        [HttpGet("consulta")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<LocalizacionResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<LocalizacionResponse>>>> Consulta(
            [FromQuery] LocalizacionFiltroRequest filtro,
            CancellationToken cancellationToken = default)
        {
            var response = await _localizacionService.BuscarLocalizacionesAsync(filtro, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<LocalizacionResponse>>.SuccessResponse(response));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<LocalizacionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<LocalizacionResponse?>>> ObtenerPorId(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var response = await _localizacionService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<LocalizacionResponse?>.SuccessResponse(response));
        }

        /// <remarks>El código de localización se genera en servidor (único, automático).</remarks>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LocalizacionResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<LocalizacionResponse>>> Crear(
            [FromBody] CrearLocalizacionRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _localizacionService.CrearLocalizacionAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdLocalizacion, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<LocalizacionResponse>.SuccessResponse(response, "Localizacion creada exitosamente"));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
            [FromRoute] int id,
            [FromBody] ActualizarLocalizacionRequest request,
            CancellationToken cancellationToken)
        {
            request.IdLocalizacion = id;
            var response = await _localizacionService.ActualizarLocalizacionAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [AllowAnonymous]
        [HttpPost("buscar")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<LocalizacionResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<LocalizacionResponse>>>> Buscar(
            [FromBody] LocalizacionFiltroRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _localizacionService.BuscarLocalizacionesAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<LocalizacionResponse>>.SuccessResponse(response));
        }

        /// <param name="forzar">Si hay vehículos operativos asignados, debe ser true para confirmar.</param>
        [HttpPost("{id:int}/inactivar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar(
            [FromRoute] int id,
            [FromQuery] bool forzar = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _localizacionService.InactivarLocalizacionAsync(id, forzar, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
