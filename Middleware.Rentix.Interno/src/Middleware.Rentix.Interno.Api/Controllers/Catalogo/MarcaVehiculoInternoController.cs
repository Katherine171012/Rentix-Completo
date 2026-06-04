using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Catalogo.MarcaVehiculo;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Catalogo;

[ApiController]
[AllowAnonymous]
[Tags("Marcas de Vehículo")]
[Route("api/v1/interno/marcas-vehiculo")]
public sealed class MarcaVehiculoInternoController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Catalogo;
    public MarcaVehiculoInternoController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<MarcaVehiculoResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar([FromQuery] bool soloActivos = false, CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Catalogo.MarcasVehiculo, cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<MarcaVehiculoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Catalogo.MarcasVehiculo}/{id}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<MarcaVehiculoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearMarcaVehiculoRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Catalogo.MarcasVehiculo, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarMarcaVehiculoRequest request, CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Catalogo.MarcasVehiculo}/{id}", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Inactivar([FromRoute] int id, [FromQuery] bool forzar = false, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Catalogo.MarcasVehiculo}/{id}/inactivar", cancellationToken);
}
