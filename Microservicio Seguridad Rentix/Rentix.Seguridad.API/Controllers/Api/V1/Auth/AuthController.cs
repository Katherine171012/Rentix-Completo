using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Seguridad.API.Models.Common;
using Rentix.Seguridad.Business.DTOs.Auth;
using Rentix.Seguridad.Business.Interfaces;

namespace Rentix.Seguridad.API.Controllers.Api.V1.Auth;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _authService.LoginAsync(request, cancellationToken);
        return Ok(ApiResponse<LoginResponse>.SuccessResponse(response, "Login exitoso"));
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<RegisterUsuarioResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<RegisterUsuarioResponse>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<RegisterUsuarioResponse>>> RegisterUsuario(
        [FromBody] RegisterUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterUsuarioAsync(request, cancellationToken);
        if (!result.Success)
            return BadRequest(ApiResponse<RegisterUsuarioResponse>.ErrorResponse(result.Message, result.Errors));

        return CreatedAtAction(
            nameof(Login),
            new { version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<RegisterUsuarioResponse>.SuccessResponse(result.Data!, result.Message));
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<object?>> Logout() =>
        Ok(ApiResponse<object?>.SuccessResponse(null, "Sesión cerrada. Elimine el token almacenado en el cliente."));
}
