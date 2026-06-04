using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Reservas;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Reservas;

[ApiController]
[AllowAnonymous]
[Tags("Facturas")]
[Route("api/v1/facturas")]
public sealed class FacturaController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Reservas;
    public FacturaController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FacturaResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar(CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Reservas.Facturas, cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<FacturaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Reservas.Facturas}/{id}", cancellationToken);

    [HttpPost("generar")]
    [ProducesResponseType(typeof(ApiResponse<FacturaResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Generar([FromBody] GenerarFacturaRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Reservas.Facturas}/generar", cancellationToken);

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<FacturaResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Buscar([FromBody] FacturaFiltroRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Reservas.Facturas}/buscar", cancellationToken);

    [HttpGet("consulta")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<FacturaResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Consulta([FromQuery] FacturaFiltroRequest request, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Reservas.Facturas}/consulta", cancellationToken);

    [HttpPost("{id:int}/anular")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Anular([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Reservas.Facturas}/{id}/anular", cancellationToken);

    [HttpGet("reserva/{reservaId:int}")]
    [ProducesResponseType(typeof(ApiResponse<FacturaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorReserva([FromRoute] int reservaId, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Reservas.Facturas}/reserva/{reservaId}", cancellationToken);

    [HttpGet("cliente/{clienteId:int}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FacturaResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> ListarPorCliente([FromRoute] int clienteId, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Reservas.Facturas}/cliente/{clienteId}", cancellationToken);

    [HttpGet("{id:int}/impresion")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Imprimir([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Reservas.Facturas}/{id}/impresion", cancellationToken);
}
