using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Catalogo.CategoriaVehiculo;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Catalogo;

[ApiController]
[AllowAnonymous]
[Tags("Categorías de Vehículo")]
[Route("api/v1/interno/categorias-vehiculo")]
public sealed class CategoriaVehiculoInternoController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Catalogo;
    public CategoriaVehiculoInternoController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoriaVehiculoResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar([FromQuery] bool soloActivos = false, CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Catalogo.CategoriasVehiculo, cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaVehiculoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Catalogo.CategoriasVehiculo}/{id}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CategoriaVehiculoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearCategoriaVehiculoRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Catalogo.CategoriasVehiculo, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarCategoriaVehiculoRequest request, CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Catalogo.CategoriasVehiculo}/{id}", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Inactivar([FromRoute] int id, [FromQuery] bool forzar = false, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Catalogo.CategoriasVehiculo}/{id}/inactivar", cancellationToken);
}
