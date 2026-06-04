using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Catalogo.Vehiculo;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Catalogo;

[ApiController]
[AllowAnonymous]
[Tags("Vehículos")]
[Route("api/v1/interno/vehiculos")]
public sealed class VehiculoInternoController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Catalogo;
    public VehiculoInternoController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehiculoResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar(
        [FromQuery] bool soloActivos = false,
        [FromQuery] bool inactivosAlFinal = false,
        CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Catalogo.Vehiculos, cancellationToken);

    [HttpGet("consulta")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<VehiculoResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Consulta(
        [FromQuery] VehiculoFiltroRequest filtro,
        CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Catalogo.Vehiculos}/consulta", cancellationToken);

    [HttpGet("catalogo")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehiculoResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Catalogo(CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Catalogo.Vehiculos}/catalogo", cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<VehiculoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Catalogo.Vehiculos}/{id}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<VehiculoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearVehiculoRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Catalogo.Vehiculos, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarVehiculoRequest request,
        [FromQuery] bool forzarCambioLocalizacion = false,
        CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Catalogo.Vehiculos}/{id}", cancellationToken);

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<VehiculoResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Buscar([FromBody] VehiculoFiltroRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Catalogo.Vehiculos}/buscar", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Inactivar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Catalogo.Vehiculos}/{id}/inactivar", cancellationToken);

    [HttpPost("{id:int}/activar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Activar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Catalogo.Vehiculos}/{id}/activar", cancellationToken);
}
