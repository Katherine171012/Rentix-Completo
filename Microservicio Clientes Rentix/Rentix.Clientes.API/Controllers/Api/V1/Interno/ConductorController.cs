using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Clientes.API.Constants;
using Rentix.Clientes.API.Models.Common;
using Rentix.Clientes.Business.Common;
using Rentix.Clientes.Business.DTOs.Booking;
using Rentix.Clientes.Business.DTOs.Conductor;
using Rentix.Clientes.Business.Interfaces;

namespace Rentix.Clientes.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminOVendedorOClienteCsv)]
[Route("api/v{version:apiVersion}/interno/conductores")]
public class ConductorController : ControllerBase
{
    private readonly IConductorService _service;

    public ConductorController(IConductorService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ConductorResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ConductorResponse>>>> Listar(
        [FromQuery] bool soloActivos = false,
        [FromQuery] bool inactivosAlFinal = true,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.ListarConductoresAsync(soloActivos, inactivosAlFinal, cancellationToken);
        return Ok(ApiResponse<IEnumerable<ConductorResponse>>.SuccessResponse(response));
    }

    [HttpGet("consulta")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ConductorResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BusinessPagedResult<ConductorResponse>>>> Consulta(
        [FromQuery] ConductorFiltroRequest filtro,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.BuscarConductoresAsync(filtro, cancellationToken);
        return Ok(ApiResponse<BusinessPagedResult<ConductorResponse>>.SuccessResponse(response));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ConductorResponse?>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ConductorResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<ConductorResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<ConductorResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ConductorResponse>>> Crear(
        [FromBody] CrearConductorRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
            request.CreadoPorUsuario = User.Identity?.Name;
        var response = await _service.CrearConductorAsync(request, cancellationToken);
        var msg = response.Advertencias.Count > 0 ? "Conductor creado con advertencias." : "Conductor creado exitosamente";
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdConductor, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<ConductorResponse>.SuccessResponse(response, msg));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<ConductorResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ConductorResponse>>> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarConductorRequest request,
        CancellationToken cancellationToken)
    {
        request.IdConductor = id;
        request.ModificadoPorUsuario = User.Identity?.Name ?? "sistema";
        var response = await _service.ActualizarConductorAsync(request, cancellationToken);
        return Ok(ApiResponse<ConductorResponse>.SuccessResponse(response, response.Advertencias.Count > 0
            ? "Conductor actualizado con advertencias."
            : "Conductor actualizado exitosamente."));
    }

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ConductorResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BusinessPagedResult<ConductorResponse>>>> Buscar(
        [FromBody] ConductorFiltroRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.BuscarConductoresAsync(request, cancellationToken);
        return Ok(ApiResponse<BusinessPagedResult<ConductorResponse>>.SuccessResponse(response));
    }

    [HttpPost("obtener-o-crear")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<BookingConductorIdResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BookingConductorIdResponse>>> ObtenerOCrearBooking(
        [FromBody] BookingObtenerOCrearConductorRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.ObtenerOCrearConductorBookingAsync(request, cancellationToken);
        return Ok(ApiResponse<BookingConductorIdResponse>.SuccessResponse(result));
    }

    [HttpPost("{id:int}/inactivar")]
    [Authorize(Roles = RolesAplicacion.AdminOVendedorCsv)]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
    {
        var usuario = User.Identity?.Name;
        var response = await _service.InactivarConductorAsync(id, usuario, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
