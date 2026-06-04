using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Factura;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
    [Route("api/v{version:apiVersion}/facturas")]
    public class FacturaController : ControllerBase
    {
        private readonly IFacturaService _facturaService;

        public FacturaController(IFacturaService facturaService)
        {
            _facturaService = facturaService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<FacturaResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<FacturaResponse>>>> Listar(CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            var response = await _facturaService.ListarFacturasAsync(User.Identity?.Name, esAdmin, cancellationToken);
            return Ok(ApiResponse<IEnumerable<FacturaResponse>>.SuccessResponse(response));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<FacturaResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<FacturaResponse?>>> ObtenerPorId(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            var response = await _facturaService.ObtenerPorIdAsync(id, User.Identity?.Name, esAdmin, cancellationToken);
            return Ok(ApiResponse<FacturaResponse?>.SuccessResponse(response));
        }

        [HttpPost("generar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<FacturaResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<FacturaResponse>>> Generar(
            [FromBody] GenerarFacturaRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _facturaService.GenerarFacturaAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdFactura, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<FacturaResponse>.SuccessResponse(response, "Factura generada exitosamente"));
        }

        [HttpPost("buscar")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<FacturaResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<FacturaResponse>>>> Buscar(
            [FromBody] FacturaFiltroRequest request,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            if (!esAdmin && !string.IsNullOrWhiteSpace(User.Identity?.Name))
                request.FacCreadoPorUsuario = User.Identity!.Name;
            var response = await _facturaService.BuscarFacturasAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<FacturaResponse>>.SuccessResponse(response));
        }

        /// <summary>Consulta de solo lectura por filtros vía query string.</summary>
        [HttpGet("consulta")]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<FacturaResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<FacturaResponse>>>> Consulta(
            [FromQuery] FacturaFiltroRequest request,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            if (!esAdmin && !string.IsNullOrWhiteSpace(User.Identity?.Name))
                request.FacCreadoPorUsuario = User.Identity!.Name;
            var response = await _facturaService.BuscarFacturasAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<FacturaResponse>>.SuccessResponse(response));
        }

        [HttpPost("{id:int}/anular")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Anular(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var response = await _facturaService.AnularFacturaAsync(id, usuario, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpGet("reserva/{reservaId:int}")]
        [ProducesResponseType(typeof(ApiResponse<FacturaResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<FacturaResponse?>>> ObtenerPorReserva(
            [FromRoute] int reservaId,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            var response = await _facturaService.ObtenerPorReservaAsync(reservaId, User.Identity?.Name, esAdmin, cancellationToken);
            return Ok(ApiResponse<FacturaResponse?>.SuccessResponse(response));
        }

        [HttpGet("cliente/{clienteId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<FacturaResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<FacturaResponse>>>> ListarPorCliente(
            [FromRoute] int clienteId,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            var response = await _facturaService.ListarPorClienteAsync(clienteId, User.Identity?.Name, esAdmin, cancellationToken);
            return Ok(ApiResponse<IEnumerable<FacturaResponse>>.SuccessResponse(response));
        }

        [HttpGet("{id:int}/impresion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Imprimir(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var esAdmin = User.IsInRole(RolesAplicacion.Admin);
            var texto = await _facturaService.GenerarTextoImpresionAsync(id, User.Identity?.Name, esAdmin, cancellationToken);
            var bytes = Encoding.UTF8.GetBytes(texto);
            return File(bytes, "text/plain; charset=utf-8", $"factura-{id}.txt");
        }
    }
}
