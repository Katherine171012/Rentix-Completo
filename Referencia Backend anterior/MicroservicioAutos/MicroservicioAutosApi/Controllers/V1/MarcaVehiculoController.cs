using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.MarcaVehiculo;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [Route("api/v{version:apiVersion}/marcas-vehiculo")]
    public class MarcaVehiculoController : ControllerBase
    {
        private readonly IMarcaVehiculoService _marcaVehiculoService;

        public MarcaVehiculoController(IMarcaVehiculoService marcaVehiculoService)
        {
            _marcaVehiculoService = marcaVehiculoService;
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<MarcaVehiculoResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<MarcaVehiculoResponse>>>> Listar(
            [FromQuery] bool soloActivos = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _marcaVehiculoService.ListarMarcasAsync(soloActivos, cancellationToken);
            return Ok(ApiResponse<IEnumerable<MarcaVehiculoResponse>>.SuccessResponse(response));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<MarcaVehiculoResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<MarcaVehiculoResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _marcaVehiculoService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<MarcaVehiculoResponse?>.SuccessResponse(response));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<MarcaVehiculoResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<MarcaVehiculoResponse>>> Crear([FromBody] CrearMarcaVehiculoRequest request, CancellationToken cancellationToken)
        {
            var response = await _marcaVehiculoService.CrearMarcaAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdMarca, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<MarcaVehiculoResponse>.SuccessResponse(response, "Marca de vehiculo creada exitosamente"));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar([FromRoute] int id, [FromBody] ActualizarMarcaVehiculoRequest request, CancellationToken cancellationToken)
        {
            request.IdMarca = id;
            var response = await _marcaVehiculoService.ActualizarMarcaAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/inactivar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar(
            [FromRoute] int id,
            [FromQuery] bool forzar = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _marcaVehiculoService.InactivarMarcaAsync(id, forzar, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
