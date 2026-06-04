using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.ReservaExtra;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
    [Route("api/v{version:apiVersion}/reservas-extras")]
    public class ReservaExtraController : ControllerBase
    {
        private readonly IReservaExtraService _reservaExtraService;

        public ReservaExtraController(IReservaExtraService reservaExtraService)
        {
            _reservaExtraService = reservaExtraService;
        }

        [HttpPost("agregar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Agregar([FromBody] AgregarReservaExtraRequest request, CancellationToken cancellationToken)
        {
            var response = await _reservaExtraService.AgregarExtraAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("quitar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Quitar([FromQuery] int idReservaXExtra, CancellationToken cancellationToken)
        {
            var response = await _reservaExtraService.QuitarExtraAsync(idReservaXExtra, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaExtraResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ReservaExtraResponse>>>> Listar([FromQuery] int idReserva, CancellationToken cancellationToken)
        {
            var response = await _reservaExtraService.ListarExtrasPorReservaAsync(idReserva, cancellationToken);
            return Ok(ApiResponse<IEnumerable<ReservaExtraResponse>>.SuccessResponse(response));
        }
    }
}
