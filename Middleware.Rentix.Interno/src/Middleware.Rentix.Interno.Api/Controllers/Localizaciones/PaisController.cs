using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Localizaciones.Pais;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Localizaciones;

[ApiController]
[AllowAnonymous]
[Tags("Países")]
[Route("api/v1/interno/paises")]
public sealed class PaisController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Localizaciones;
    public PaisController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PaisResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar([FromQuery] bool soloActivos = false, CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Localizaciones.Paises, cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<PaisResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Localizaciones.Paises}/{id}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PaisResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearPaisRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Localizaciones.Paises, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarPaisRequest request, CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Localizaciones.Paises}/{id}", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public Task<ActionResult> Inactivar([FromRoute] int id, [FromQuery] bool forzar = false, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Localizaciones.Paises}/{id}/inactivar", cancellationToken);
}
