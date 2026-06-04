using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Extra;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [Route("api/v{version:apiVersion}/extras")]
    public class ExtraController : ControllerBase
    {
        private readonly IExtraService _extraService;

        public ExtraController(IExtraService extraService)
        {
            _extraService = extraService;
        }

        /// <param name="soloActivos">true = solo ACT (selectores en reserva); false = catálogo administrativo.</param>
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ExtraResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ExtraResponse>>>> Listar(
            [FromQuery] bool soloActivos = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _extraService.ListarExtrasAsync(soloActivos, cancellationToken);
            return Ok(ApiResponse<IEnumerable<ExtraResponse>>.SuccessResponse(response));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ExtraResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ExtraResponse?>>> ObtenerPorId(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var response = await _extraService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<ExtraResponse?>.SuccessResponse(response));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ExtraResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<ExtraResponse>>> Crear(
            [FromBody] CrearExtraRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _extraService.CrearExtraAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdExtra, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<ExtraResponse>.SuccessResponse(response, "Extra creado exitosamente"));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
            [FromRoute] int id,
            [FromBody] ActualizarExtraRequest request,
            CancellationToken cancellationToken)
        {
            request.IdExtra = id;
            var response = await _extraService.ActualizarExtraAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/inactivar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _extraService.InactivarExtraAsync(id, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
