using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Ciudad;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [Route("api/v{version:apiVersion}/ciudades")]
    public class CiudadController : ControllerBase
    {
        private readonly ICiudadService _ciudadService;

        public CiudadController(ICiudadService ciudadService)
        {
            _ciudadService = ciudadService;
        }

        /// <param name="soloActivos">true = solo ACT (selectores); false = catálogo administrativo.</param>
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CiudadResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<CiudadResponse>>>> Listar(
            [FromQuery] bool soloActivos = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _ciudadService.ListarCiudadesAsync(soloActivos, cancellationToken);
            return Ok(ApiResponse<IEnumerable<CiudadResponse>>.SuccessResponse(response));
        }

        /// <param name="soloActivos">true = solo ACT (selectores al crear localización, etc.).</param>
        [AllowAnonymous]
        [HttpGet("pais/{idPais:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CiudadResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<CiudadResponse>>>> ListarPorPais(
            [FromRoute] int idPais,
            [FromQuery] bool soloActivos = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _ciudadService.ListarCiudadesPorPaisAsync(idPais, soloActivos, cancellationToken);
            return Ok(ApiResponse<IEnumerable<CiudadResponse>>.SuccessResponse(response));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CiudadResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CiudadResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _ciudadService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<CiudadResponse?>.SuccessResponse(response));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CiudadResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<CiudadResponse>>> Crear([FromBody] CrearCiudadRequest request, CancellationToken cancellationToken)
        {
            var response = await _ciudadService.CrearCiudadAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdCiudad, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<CiudadResponse>.SuccessResponse(response, "Ciudad creada exitosamente"));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar([FromRoute] int id, [FromBody] ActualizarCiudadRequest request, CancellationToken cancellationToken)
        {
            request.IdCiudad = id;
            var response = await _ciudadService.ActualizarCiudadAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [AllowAnonymous]
        [HttpPost("buscar")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<CiudadResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<CiudadResponse>>>> Buscar([FromBody] CiudadFiltroRequest request, CancellationToken cancellationToken)
        {
            var response = await _ciudadService.BuscarCiudadesAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<CiudadResponse>>.SuccessResponse(response));
        }

        /// <param name="forzar">Si hay localizaciones activas en la ciudad, debe ser true para confirmar.</param>
        [HttpPost("{id:int}/inactivar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar(
            [FromRoute] int id,
            [FromQuery] bool forzar = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _ciudadService.InactivarCiudadAsync(id, forzar, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
