using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Cliente;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
    [Route("api/v{version:apiVersion}/clientes")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClienteController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ClienteResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ClienteResponse>>>> Listar(
            [FromQuery] bool soloActivos = false,
            [FromQuery] bool inactivosAlFinal = true,
            CancellationToken cancellationToken = default)
        {
            var esAdminOVendedor = User.IsInRole(RolesAplicacion.Admin)
                || User.IsInRole(RolesAplicacion.AdminLegacy)
                || User.IsInRole(RolesAplicacion.Vendedor);

            if (!esAdminOVendedor)
            {
                var username = User.Identity?.Name;
                var cliente = await _clienteService.ObtenerPorUsernameAsync(username ?? string.Empty, cancellationToken);
                if (cliente == null)
                    return Forbid();

                return Ok(ApiResponse<IEnumerable<ClienteResponse>>.SuccessResponse(new[] { cliente }));
            }

            var response = await _clienteService.ListarClientesAsync(soloActivos, inactivosAlFinal, cancellationToken);
            return Ok(ApiResponse<IEnumerable<ClienteResponse>>.SuccessResponse(response));
        }

        [HttpGet("consulta")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ClienteResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<ClienteResponse>>>> Consulta(
            [FromQuery] ClienteFiltroRequest filtro,
            CancellationToken cancellationToken = default)
        {
            var response = await _clienteService.BuscarClientesPaginadoAsync(filtro, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<ClienteResponse>>.SuccessResponse(response));
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ClienteResponse?>>> ObtenerPorId(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var response = await _clienteService.ObtenerPorIdAsync(id, cancellationToken);
            return Ok(ApiResponse<ClienteResponse?>.SuccessResponse(response));
        }

        [HttpGet("identificacion/{numero}")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ClienteResponse?>>> ObtenerPorIdentificacion(
            [FromRoute] string numero,
            CancellationToken cancellationToken)
        {
            var response = await _clienteService.ObtenerPorIdentificacionAsync(numero, cancellationToken);
            return Ok(ApiResponse<ClienteResponse?>.SuccessResponse(response));
        }

        [HttpPost]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ClienteResponse>>> Crear(
            [FromBody] CrearClienteRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _clienteService.CrearClienteAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.IdCliente, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<ClienteResponse>.SuccessResponse(response, "Cliente creado exitosamente"));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ClienteResponse>>> Actualizar(
            [FromRoute] int id,
            [FromBody] ActualizarClienteRequest request,
            CancellationToken cancellationToken)
        {
            request.IdCliente = id;
            var response = await _clienteService.ActualizarClienteAsync(request, cancellationToken);
            var msg = response.Advertencias.Count > 0 ? "Cliente actualizado con advertencias." : "Cliente actualizado exitosamente.";
            return Ok(ApiResponse<ClienteResponse>.SuccessResponse(response, msg));
        }

        [HttpPost("buscar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ClienteResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BusinessPagedResult<ClienteResponse>>>> Buscar(
            [FromBody] ClienteFiltroRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _clienteService.BuscarClientesPaginadoAsync(request, cancellationToken);
            return Ok(ApiResponse<BusinessPagedResult<ClienteResponse>>.SuccessResponse(response));
        }

        /// <param name="forzar">Si hay reservas PEN/CON vigentes o futuras, debe ser true para confirmar la baja lógica.</param>
        [HttpPost("{id:int}/inactivar")]
        [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar(
            [FromRoute] int id,
            [FromQuery] bool forzar = false,
            CancellationToken cancellationToken = default)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var response = await _clienteService.InactivarClienteAsync(id, usuario, forzar, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }
    }
}
