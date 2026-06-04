using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Seguridad.Rol;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Seguridad;

[ApiController]
[AllowAnonymous]
[Tags("Roles")]
[Route("api/v1/interno/roles")]
public sealed class RolController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Seguridad;
    public RolController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<RolResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar(CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Seguridad.Roles, cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<RolResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Seguridad.Roles}/{id}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RolResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearRolRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Seguridad.Roles, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarRolRequest request, CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Seguridad.Roles}/{id}", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Inactivar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.Roles}/{id}/inactivar", cancellationToken);
}
