using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Seguridad.Usuario;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Seguridad;

[ApiController]
[AllowAnonymous]
[Tags("Usuarios")]
[Route("api/v1/interno/usuarios")]
public sealed class UsuarioController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Seguridad;
    public UsuarioController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UsuarioResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar(CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Seguridad.Usuarios, cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Seguridad.Usuarios}/{id}", cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Crear([FromBody] CrearUsuarioRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost(RentixInternoApiPaths.Seguridad.Usuarios, cancellationToken);

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Actualizar([FromRoute] int id, [FromBody] ActualizarUsuarioRequest request, CancellationToken cancellationToken = default) =>
        ProxyPut($"{RentixInternoApiPaths.Seguridad.Usuarios}/{id}", cancellationToken);

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Inactivar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.Usuarios}/{id}/inactivar", cancellationToken);

    [HttpPost("{id:int}/activar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Activar([FromRoute] int id, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.Usuarios}/{id}/activar", cancellationToken);

    [HttpPost("{id:int}/cambiar-clave")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> CambiarClave([FromRoute] int id, [FromBody] CambiarClaveUsuarioRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.Usuarios}/{id}/cambiar-clave", cancellationToken);
}
