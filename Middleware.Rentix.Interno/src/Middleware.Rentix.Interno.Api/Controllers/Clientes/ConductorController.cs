using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Clientes.Booking;
using Middleware.Rentix.Interno.Business.DTOs.Clientes.Conductor;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Clientes;

[ApiController]
[AllowAnonymous]
[Tags("Conductores")]
[Route("api/v1/interno/conductores")]
public sealed class ConductorController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Clientes;
    public ConductorController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ConductorResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar(
        [FromQuery] bool soloActivos = false,
        [FromQuery] bool inactivosAlFinal = true,
        CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Clientes.Conductores, cancellationToken);

    [HttpGet("consulta")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ConductorResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Consulta(
        [FromQuery] ConductorFiltroRequest filtro,
        CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Clientes.Conductores}/consulta", cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ConductorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Clientes.Conductores}/{id}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ConductorResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearConductorRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Clientes.Conductores, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ConductorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarConductorRequest request, CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Clientes.Conductores}/{id}", cancellationToken);

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ConductorResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Buscar([FromBody] ConductorFiltroRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Clientes.Conductores}/buscar", cancellationToken);

    [HttpPost("obtener-o-crear")]
    [ProducesResponseType(typeof(ApiResponse<BookingConductorIdResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> ObtenerOCrear([FromBody] BookingObtenerOCrearConductorRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Clientes.Conductores}/obtener-o-crear", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Inactivar([FromRoute] int id, [FromQuery] bool forzar = false, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Clientes.Conductores}/{id}/inactivar", cancellationToken);
}
