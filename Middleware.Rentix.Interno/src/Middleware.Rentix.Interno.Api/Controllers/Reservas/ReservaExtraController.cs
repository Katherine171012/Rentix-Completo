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
[Tags("Extras de Reserva")]
[Route("api/v1/reservas-extras")]
public sealed class ReservaExtraController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Reservas;
    public ReservaExtraController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpPost("agregar")]
    [ProducesResponseType(typeof(ApiResponse<ReservaExtraResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Agregar([FromBody] AgregarReservaExtraRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Reservas.ReservasExtras}/agregar", cancellationToken);

    [HttpPost("quitar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Quitar([FromQuery] int idReservaXExtra, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Reservas.ReservasExtras}/quitar", cancellationToken);

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaExtraResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar([FromQuery] int idReserva, CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Reservas.ReservasExtras, cancellationToken);
}
