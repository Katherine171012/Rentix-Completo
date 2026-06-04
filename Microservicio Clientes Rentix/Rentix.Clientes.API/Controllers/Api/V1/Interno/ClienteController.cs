using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rentix.Clientes.API.Constants;
using Rentix.Clientes.API.Models.Common;
using Rentix.Clientes.Business.Common;
using Rentix.Clientes.Business.DTOs.Booking;
using Rentix.Clientes.Business.DTOs.Cliente;
using Rentix.Clientes.Business.Interfaces;

namespace Rentix.Clientes.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
[Route("api/v{version:apiVersion}/interno/clientes")]
public class ClienteController : ControllerBase
{
    private readonly IClienteService _service;
    private readonly ILogger<ClienteController> _logger;

    public ClienteController(IClienteService service, ILogger<ClienteController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ClienteResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ClienteResponse>>>> Listar(
        [FromQuery] bool soloActivos = false,
        [FromQuery] bool inactivosAlFinal = true,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "Listar clientes: soloActivos={SoloActivos}, inactivosAlFinal={InactivosAlFinal}",
            soloActivos,
            inactivosAlFinal);

        var esAdminOVendedor = User.IsInRole(RolesAplicacion.Admin)
            || User.IsInRole(RolesAplicacion.AdminLegacy)
            || User.IsInRole(RolesAplicacion.Vendedor);

        if (!esAdminOVendedor)
        {
            var username = User.Identity?.Name;
            var cliente = await _service.ObtenerPorUsernameAsync(username ?? string.Empty, cancellationToken);
            if (cliente is null)
                return Forbid();

            return Ok(ApiResponse<IEnumerable<ClienteResponse>>.SuccessResponse(new[] { cliente }));
        }

        var response = await _service.ListarClientesAsync(soloActivos, inactivosAlFinal, cancellationToken);
        return Ok(ApiResponse<IEnumerable<ClienteResponse>>.SuccessResponse(response));
    }

    [HttpGet("consulta")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ClienteResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BusinessPagedResult<ClienteResponse>>>> Consulta(
        [FromQuery] ClienteFiltroRequest filtro,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.BuscarClientesPaginadoAsync(filtro, cancellationToken);
        return Ok(ApiResponse<BusinessPagedResult<ClienteResponse>>.SuccessResponse(response));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ClienteResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<ClienteResponse?>.SuccessResponse(response));
    }

    [HttpGet("identificacion/{numero}")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse?>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ClienteResponse?>>> ObtenerPorIdentificacion(
        [FromRoute] string numero,
        CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdentificacionAsync(numero, cancellationToken);
        return Ok(ApiResponse<ClienteResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ClienteResponse>>> Crear(
        [FromBody] CrearClienteRequest request,
        CancellationToken cancellationToken)
    {
        var usuario = User.Identity?.Name;
        var response = await _service.CrearClienteAsync(request, usuario, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdCliente, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<ClienteResponse>.SuccessResponse(response, "Cliente creado exitosamente"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ClienteResponse>>> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarClienteRequest request,
        CancellationToken cancellationToken)
    {
        request.IdCliente = id;
        var response = await _service.ActualizarClienteAsync(request, User.Identity?.Name, cancellationToken);
        var msg = response.Advertencias.Count > 0 ? "Cliente actualizado con advertencias." : "Cliente actualizado exitosamente.";
        return Ok(ApiResponse<ClienteResponse>.SuccessResponse(response, msg));
    }

    [HttpPost("buscar")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ClienteResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BusinessPagedResult<ClienteResponse>>>> Buscar(
        [FromBody] ClienteFiltroRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.BuscarClientesPaginadoAsync(request, cancellationToken);
        return Ok(ApiResponse<BusinessPagedResult<ClienteResponse>>.SuccessResponse(response));
    }

    /// <summary>
    /// Booking V2: usado por Middleware con header X-Internal-Service-Key.
    /// AllowAnonymous permite probar en Swagger; en producción el middleware debe enviar la clave interna.
    /// </summary>
    [HttpPost("obtener-o-crear")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<BookingClienteIdResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<ApiResponse<BookingClienteIdResponse>>> ObtenerOCrearBooking(
        [FromBody] BookingObtenerOCrearClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Booking obtener-o-crear cliente: {Tipo} {Numero}",
            request.TipoIdentificacion,
            request.NumeroIdentificacion);

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var result = await _service.ObtenerOCrearClienteBookingAsync(request, cancellationToken);
        sw.Stop();

        _logger.LogInformation(
            "Booking obtener-o-crear cliente OK IdCliente={IdCliente} en {ElapsedMs}ms",
            result.IdCliente,
            sw.ElapsedMilliseconds);

        return Ok(ApiResponse<BookingClienteIdResponse>.SuccessResponse(result));
    }

    /// <param name="forzar">Reservado por compatibilidad con el monolito; en este micro no valida reservas.</param>
    [HttpPost("{id:int}/inactivar")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar(
        [FromRoute] int id,
        [FromQuery] bool forzar = false,
        CancellationToken cancellationToken = default)
    {
        var usuario = User.Identity?.Name ?? "sistema";
        var response = await _service.InactivarClienteAsync(id, usuario, forzar, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
