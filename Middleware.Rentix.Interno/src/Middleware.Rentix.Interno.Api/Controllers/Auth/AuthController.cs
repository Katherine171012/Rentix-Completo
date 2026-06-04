using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Seguridad.Auth;

namespace Middleware.Rentix.Interno.Api.Controllers.Auth;

[ApiController]
[AllowAnonymous]
[Tags("Autenticación")]
[Route("api/v1/auth")]
public sealed class AuthController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Seguridad;
    public AuthController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.Auth}/login", cancellationToken);

    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<RegisterUsuarioResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Register([FromBody] RegisterUsuarioRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.Auth}/register", cancellationToken);

    [HttpPost("logout")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public Task<ActionResult> Logout(CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.Auth}/logout", cancellationToken);
}
