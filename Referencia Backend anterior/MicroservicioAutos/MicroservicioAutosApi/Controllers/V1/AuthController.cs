using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.DTOs.Auth;
using MicroservicioAutosBusiness.Interfaces;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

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

        /// <summary>Registro ecommerce: cliente existente o nuevo + usuario + rol CLIENTE (transacción única).</summary>
        [AllowAnonymous]
        [HttpPost("register-cliente")]
        [ProducesResponseType(typeof(ApiResponse<RegisterClienteResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<RegisterClienteResponse>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<RegisterClienteResponse>>> RegisterCliente(
            [FromBody] RegisterClienteRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _authService.RegisterClienteAsync(request, cancellationToken);
            if (!result.Success)
            {
                return BadRequest(ApiResponse<RegisterClienteResponse>.ErrorResponse(result.Message, result.Errors));
            }

            return CreatedAtAction(
                nameof(Login),
                new { version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1" },
                ApiResponse<RegisterClienteResponse>.SuccessResponse(result.Data!, result.Message));
        }

        /// <summary>JWT sin estado: el cliente debe descartar el token. Este endpoint confirma el cierre de sesión.</summary>
        [AllowAnonymous]
        [HttpPost("logout")]
        [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
        public ActionResult<ApiResponse<object?>> Logout()
        {
            return Ok(ApiResponse<object?>.SuccessResponse(null, "Sesión cerrada. Elimine el token almacenado en el cliente."));
        }
    }
}
