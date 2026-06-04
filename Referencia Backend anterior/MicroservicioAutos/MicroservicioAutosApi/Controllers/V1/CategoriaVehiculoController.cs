using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.CategoriaVehiculo;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [Route("api/v{version:apiVersion}/categorias-vehiculo")]
    public class CategoriaVehiculoController : ControllerBase
    {
        private readonly ICategoriaVehiculoService _categoriaVehiculoService;

        public CategoriaVehiculoController(ICategoriaVehiculoService categoriaVehiculoService)
        {
            _categoriaVehiculoService = categoriaVehiculoService;
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoriaVehiculoResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<CategoriaVehiculoResponse>>>> Listar(
            [FromQuery] bool soloActivos = false,
            CancellationToken cancellationToken = default)
        {
            var response = await _categoriaVehiculoService.ListarCategoriasAsync(soloActivos, cancellationToken);
            return Ok(ApiResponse<IEnumerable<CategoriaVehiculoResponse>>.SuccessResponse(response));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CategoriaVehiculoResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CategoriaVehiculoResponse?>>> ObtenerPorId(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var response = await _categoriaVehiculoService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<CategoriaVehiculoResponse?>.SuccessResponse(response));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoriaVehiculoResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<CategoriaVehiculoResponse>>> Crear(
            [FromBody] CrearCategoriaVehiculoRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _categoriaVehiculoService.CrearCategoriaAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdCategoria, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<CategoriaVehiculoResponse>.SuccessResponse(response, "Categoria de vehiculo creada exitosamente"));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
            [FromRoute] int id,
            [FromBody] ActualizarCategoriaVehiculoRequest request,
            CancellationToken cancellationToken)
        {
            request.IdCategoria = id;
            var response = await _categoriaVehiculoService.ActualizarCategoriaAsync(request, cancellationToken);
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
            var response = await _categoriaVehiculoService.InactivarCategoriaAsync(id, forzar, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
