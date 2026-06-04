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
[Tags("Conductores de Reserva")]
[Route("api/v1/reservas-conductores")]
public sealed class ReservaConductorController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Reservas;
    public ReservaConductorController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpPost("asignar")]
    [ProducesResponseType(typeof(ApiResponse<ReservaConductorResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Asignar([FromBody] AsignarReservaConductorRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Reservas.ReservasConductores}/asignar", cancellationToken);

    [HttpPost("quitar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Quitar([FromQuery] int idReservaXConductor, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Reservas.ReservasConductores}/quitar", cancellationToken);

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaConductorResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar([FromQuery] int idReserva, CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Reservas.ReservasConductores, cancellationToken);
}
