using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Vehiculo;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/vehiculos")]
    public class VehiculoController : ControllerBase
    {
        private readonly IVehiculoService _vehiculoService;

        public VehiculoController(IVehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

        /// <param name="soloActivos">Solo vehiculos no inactivos (INA).</param>
        /// <param name="inactivosAlFinal">Si es false y <paramref name="soloActivos"/> es false, se mezcla el orden por modelo.</param>
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehiculoResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehiculoResponse>>>> Listar(
            [FromQuery] bool soloActivos = false,
            [FromQuery] bool inactivosAlFinal = true,
            CancellationToken cancellationToken = default)
        {
            var response = await _vehiculoService.ListarVehiculosAsync(soloActivos, inactivosAlFinal, cancellationToken);
            return Ok(ApiResponse<IEnumerable<VehiculoResponse>>.SuccessResponse(response));
        }

        /// <summary>Consulta paginada por query (mismos criterios que POST buscar).</summary>
        [AllowAnonymous]
        [HttpGet("consulta")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<VehiculoResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<VehiculoResponse>>>> Consulta(
            [FromQuery] VehiculoFiltroRequest filtro,
            CancellationToken cancellationToken = default)
        {
            var response = await _vehiculoService.BuscarVehiculosAsync(filtro, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<VehiculoResponse>>.SuccessResponse(response));
        }

        /// <summary>Catalogo publico para ecommerce: devuelve solo vehiculos activos.</summary>
        [AllowAnonymous]
        [HttpGet("catalogo")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehiculoResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehiculoResponse>>>> Catalogo(
            CancellationToken cancellationToken = default)
        {
            var response = await _vehiculoService.ListarVehiculosAsync(true, true, cancellationToken);
            return Ok(ApiResponse<IEnumerable<VehiculoResponse>>.SuccessResponse(response));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VehiculoResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<VehiculoResponse?>>> ObtenerPorId(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var response = await _vehiculoService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<VehiculoResponse?>.SuccessResponse(response));
        }

        /// <remarks>Codigo interno opcional; si no se envia se genera en servidor. Placa unica; precio > 0; año <= actual.</remarks>
        [HttpPost]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<VehiculoResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<VehiculoResponse>>> Crear(
            [FromBody] CrearVehiculoRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _vehiculoService.CrearVehiculoAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdVehiculo, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<VehiculoResponse>.SuccessResponse(response, "Vehiculo creado exitosamente"));
        }

        /// <param name="forzarCambioLocalizacion">Si hay reservas PEN/CON vigentes o futuras y cambia la sede, debe ser true.</param>
        [HttpPut("{id:int}")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
            [FromRoute] int id,
            [FromBody] ActualizarVehiculoRequest request,
            [FromQuery] bool forzarCambioLocalizacion = false,
            CancellationToken cancellationToken = default)
        {
            request.IdVehiculo = id;
            var response = await _vehiculoService.ActualizarVehiculoAsync(request, forzarCambioLocalizacion, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [AllowAnonymous]
        [HttpPost("buscar")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<VehiculoResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<VehiculoResponse>>>> Buscar(
            [FromBody] VehiculoFiltroRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _vehiculoService.BuscarVehiculosAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<VehiculoResponse>>.SuccessResponse(response));
        }

        [AllowAnonymous]
        [HttpGet("disponibles")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehiculoResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehiculoResponse>>>> BuscarDisponibles(
            [FromQuery] BuscarVehiculoDisponibleRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _vehiculoService.BuscarVehiculosDisponiblesAsync(request, cancellationToken);
            return Ok(ApiResponse<IEnumerable<VehiculoResponse>>.SuccessResponse(response));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}/disponibilidad")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> VerificarDisponibilidad(
            [FromRoute] int id,
            [FromQuery] DateTime fechaInicio,
            [FromQuery] DateTime fechaFin,
            CancellationToken cancellationToken)
        {
            var request = new VerificarDisponibilidadVehiculoRequest
            {
                IdVehiculo = id,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin
            };

            var response = await _vehiculoService.VerificarDisponibilidadAsync(request, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResponse(response));
        }

        [HttpPost("{id:int}/inactivar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _vehiculoService.InactivarVehiculoAsync(id, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/activar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Activar([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _vehiculoService.ActivarVehiculoAsync(id, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/mantenimiento")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Mantenimiento([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _vehiculoService.MarcarMantenimientoAsync(id, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/disponible")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Disponible([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _vehiculoService.MarcarDisponibleAsync(id, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
