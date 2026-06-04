using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Seguridad.UsuarioRol;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Seguridad;

[ApiController]
[AllowAnonymous]
[Tags("Roles de Usuario")]
[Route("api/v1/interno/usuarios-roles")]
public sealed class UsuarioRolController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Seguridad;
    public UsuarioRolController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpPost("asignar")]
    [ProducesResponseType(typeof(ApiResponse<UsuarioRolResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Asignar([FromBody] AsignarRolUsuarioRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.UsuariosRoles}/asignar", cancellationToken);

    [HttpPost("quitar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> Quitar([FromQuery] int idUsuarioRol, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.UsuariosRoles}/quitar", cancellationToken);

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UsuarioRolResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar([FromQuery] int idUsuario, CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Seguridad.UsuariosRoles, cancellationToken);
}
