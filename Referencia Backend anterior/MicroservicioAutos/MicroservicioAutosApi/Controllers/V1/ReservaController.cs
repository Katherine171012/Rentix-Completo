using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Reserva;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
    [Route("api/v{version:apiVersion}/reservas")]
    public class ReservaController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public ReservaController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        /// <summary>Commerce: vehiculos disponibles sin solape PEN/CON, con dias x precio (zona horaria de la localizacion).</summary>
        [AllowAnonymous]
        [HttpPost("commerce/disponibilidad-vehiculos")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehiculoDisponibleCommerceItemResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehiculoDisponibleCommerceItemResponse>>>> DisponibilidadVehiculos(
            [FromBody] BuscarVehiculosDisponiblesRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _reservaService.BuscarVehiculosDisponiblesAsync(request, cancellationToken);
            return Ok(ApiResponse<IEnumerable<VehiculoDisponibleCommerceItemResponse>>.SuccessResponse(response));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ReservaResponse>>>> Listar(CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            var response = await _reservaService.ListarReservasAsync(User.Identity?.Name, esAdmin, cancellationToken);
            return Ok(ApiResponse<IEnumerable<ReservaResponse>>.SuccessResponse(response));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ReservaResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ReservaResponse?>>> ObtenerPorId(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin) || User.IsInRole(RolesAplicacion.AdminLegacy);
            var response = await _reservaService.ObtenerPorIdAsync(id, User.Identity?.Name, esAdmin, cancellationToken);
            return Ok(ApiResponse<ReservaResponse?>.SuccessResponse(response));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ReservaResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ReservaResponse>>> Crear(
            [FromBody] CrearReservaRequest request,
            CancellationToken cancellationToken)
        {
            request.ResCreadoPorUsuario = User.Identity?.Name ?? request.ResCreadoPorUsuario ?? "sistema";
            var response = await _reservaService.CrearReservaAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdReserva, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<ReservaResponse>.SuccessResponse(response, "Reserva creada exitosamente"));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
            [FromRoute] int id,
            [FromBody] ActualizarReservaRequest request,
            CancellationToken cancellationToken)
        {
            request.IdReserva = id;
            var response = await _reservaService.ActualizarReservaAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("buscar")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ReservaResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<ReservaResponse>>>> Buscar(
            [FromBody] ReservaFiltroRequest request,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            if (!esAdmin && !string.IsNullOrWhiteSpace(User.Identity?.Name))
                request.ResCreadoPorUsuario = User.Identity!.Name;

            var response = await _reservaService.BuscarReservasAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<ReservaResponse>>.SuccessResponse(response));
        }

        /// <summary>Consulta de solo lectura por filtros via query string.</summary>
        [HttpGet("consulta")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ReservaResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<ReservaResponse>>>> Consulta(
            [FromQuery] ReservaFiltroRequest request,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            if (!esAdmin && !string.IsNullOrWhiteSpace(User.Identity?.Name))
                request.ResCreadoPorUsuario = User.Identity!.Name;

            var response = await _reservaService.BuscarReservasAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<ReservaResponse>>.SuccessResponse(response));
        }

        [HttpPost("{id:int}/confirmar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
        [ProducesResponseType(typeof(ApiResponse<ConfirmarReservaOutcome>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ConfirmarReservaOutcome>>> Confirmar(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var esAdmin = User.IsInRole(RolesAplicacion.Admin) || User.IsInRole(RolesAplicacion.AdminLegacy);
            var esVendedor = User.IsInRole(RolesAplicacion.Vendedor);
            var outcome = await _reservaService.ConfirmarReservaAsync(id, usuario, esAdmin, esVendedor, cancellationToken);
            if (!outcome.Exito)
                return Conflict(new ApiErrorResponse(outcome.Mensaje, outcome.Errores));
            return Ok(ApiResponse<ConfirmarReservaOutcome>.SuccessResponse(outcome, outcome.Mensaje));
        }

        [HttpPost("{id:int}/cancelar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Cancelar(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var esAdmin = User.IsInRole(RolesAplicacion.Admin) || User.IsInRole(RolesAplicacion.AdminLegacy);
            var esVendedor = User.IsInRole(RolesAplicacion.Vendedor);
            var response = await _reservaService.CancelarReservaAsync(id, usuario, esAdmin, esVendedor, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/reprogramar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Reprogramar(
            [FromRoute] int id,
            [FromBody] ReprogramarReservaRequest request,
            CancellationToken cancellationToken)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var response = await _reservaService.ReprogramarReservaAsync(id, request, usuario, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/iniciar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Iniciar(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var response = await _reservaService.IniciarReservaAsync(id, usuario, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("{id:int}/finalizar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Finalizar(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var response = await _reservaService.FinalizarReservaAsync(id, usuario, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
