using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Catalogo.Extra;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Catalogo;

[ApiController]
[AllowAnonymous]
[Tags("Extras")]
[Route("api/v1/interno/extras")]
public sealed class ExtraInternoController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Catalogo;
    public ExtraInternoController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ExtraResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar([FromQuery] bool soloActivos = false, CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Catalogo.Extras, cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ExtraResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Catalogo.Extras}/{id}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ExtraResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearExtraRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Catalogo.Extras, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarExtraRequest request, CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Catalogo.Extras}/{id}", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Inactivar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Catalogo.Extras}/{id}/inactivar", cancellationToken);
}
