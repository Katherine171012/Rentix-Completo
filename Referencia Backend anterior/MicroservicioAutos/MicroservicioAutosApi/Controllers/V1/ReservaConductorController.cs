using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.ReservaConductor;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
    [Route("api/v{version:apiVersion}/reservas-conductores")]
    public class ReservaConductorController : ControllerBase
    {
        private readonly IReservaConductorService _reservaConductorService;

        public ReservaConductorController(IReservaConductorService reservaConductorService)
        {
            _reservaConductorService = reservaConductorService;
        }

        [HttpPost("asignar")]
        /// <remarks>
        /// Regla de principal: solo puede existir un conductor principal por reserva.
        /// Si ya existe principal y se intenta asignar otro con <c>RxcEsPrincipal=true</c>,
        /// la API responde 409 Conflict.
        /// </remarks>
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Asignar([FromBody] AsignarReservaConductorRequest request, CancellationToken cancellationToken)
        {
            var response = await _reservaConductorService.AsignarConductorAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("quitar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Quitar([FromQuery] int idReservaXConductor, CancellationToken cancellationToken)
        {
            var response = await _reservaConductorService.QuitarConductorAsync(idReservaXConductor, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaConductorResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ReservaConductorResponse>>>> Listar([FromQuery] int idReserva, CancellationToken cancellationToken)
        {
            var response = await _reservaConductorService.ListarConductoresPorReservaAsync(idReserva, cancellationToken);
            return Ok(ApiResponse<IEnumerable<ReservaConductorResponse>>.SuccessResponse(response));
        }
    }
}
