using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Clientes.Booking;
using Middleware.Rentix.Interno.Business.DTOs.Clientes.Cliente;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Clientes;

[ApiController]
[AllowAnonymous]
[Tags("Clientes")]
[Route("api/v1/interno/clientes")]
public sealed class ClienteController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Clientes;
    public ClienteController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ClienteResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar(
        [FromQuery] bool soloActivos = false,
        [FromQuery] bool inactivosAlFinal = true,
        CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Clientes.Base, cancellationToken);

    [HttpGet("consulta")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ClienteResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Consulta(
        [FromQuery] ClienteFiltroRequest filtro,
        CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Clientes.Base}/consulta", cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Clientes.Base}/{id}", cancellationToken);

    [HttpGet("identificacion/{numero}")]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorIdentificacion([FromRoute] string numero, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Clientes.Base}/identificacion/{numero}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearClienteRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Clientes.Base, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarClienteRequest request, CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Clientes.Base}/{id}", cancellationToken);

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ClienteResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Buscar([FromBody] ClienteFiltroRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Clientes.Base}/buscar", cancellationToken);

    [HttpPost("obtener-o-crear")]
    [ProducesResponseType(typeof(ApiResponse<BookingClienteIdResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> ObtenerOCrear([FromBody] BookingObtenerOCrearClienteRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Clientes.Base}/obtener-o-crear", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Inactivar([FromRoute] int id, [FromQuery] bool forzar = false, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Clientes.Base}/{id}/inactivar", cancellationToken);
}
