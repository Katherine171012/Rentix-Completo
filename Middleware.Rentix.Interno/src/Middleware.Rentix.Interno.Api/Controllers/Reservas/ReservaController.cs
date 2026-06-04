using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Clients;
using Middleware.Rentix.Interno.Api.Helpers;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.DTOs.Reservas;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Reservas;

[ApiController]
[AllowAnonymous]
[Tags("Reservas")]
[Route("api/v1/reservas")]
public sealed class ReservaController : ControllerBase
{
    private readonly IReservasInternoClient _client;

    public ReservaController(IReservasInternoClient client) => _client = client;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar(CancellationToken cancellationToken = default) =>
        _client.ListarAsync(cancellationToken).ToActionResultTask();

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ReservaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        _client.ObtenerPorIdAsync(id, cancellationToken).ToActionResultTask();

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ReservaResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Crear([FromBody] CrearReservaRequest request, CancellationToken cancellationToken = default) =>
        _client.CrearAsync(request, cancellationToken).ToActionResultTask();

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarReservaRequest request, CancellationToken cancellationToken = default) =>
        _client.ActualizarAsync(id, request, cancellationToken).ToActionResultTask();

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ReservaResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Buscar([FromBody] ReservaFiltroRequest request, CancellationToken cancellationToken = default) =>
        _client.BuscarAsync(request, cancellationToken).ToActionResultTask();

    [HttpGet("consulta")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<ReservaResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Consulta([FromQuery] ReservaFiltroRequest request, CancellationToken cancellationToken = default) =>
        _client.ConsultaAsync(request, cancellationToken).ToActionResultTask();

    [HttpPost("{id:int}/confirmar")]
    [ProducesResponseType(typeof(ApiResponse<ConfirmarReservaOutcome>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Confirmar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        _client.ConfirmarAsync(id, cancellationToken).ToActionResultTask();

    [HttpPost("{id:int}/cancelar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Cancelar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        _client.CancelarAsync(id, cancellationToken).ToActionResultTask();

    [HttpPost("{id:int}/reprogramar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Reprogramar([FromRoute] int id, [FromBody] ReprogramarReservaRequest request, CancellationToken cancellationToken = default) =>
        _client.ReprogramarAsync(id, request, cancellationToken).ToActionResultTask();

    [HttpPost("{id:int}/iniciar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Iniciar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        _client.IniciarAsync(id, cancellationToken).ToActionResultTask();

    [HttpPost("{id:int}/finalizar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Finalizar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        _client.FinalizarAsync(id, cancellationToken).ToActionResultTask();
}
