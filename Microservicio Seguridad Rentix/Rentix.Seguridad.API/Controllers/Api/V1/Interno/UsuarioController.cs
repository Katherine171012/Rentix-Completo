using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Seguridad.API.Models.Common;
using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Usuario;
using Rentix.Seguridad.Business.Interfaces;
using Rentix.Seguridad.DataAccess.Constants;

namespace Rentix.Seguridad.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminCsv)]
[Route("api/v{version:apiVersion}/interno/usuarios")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuarioController(IUsuarioService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UsuarioResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<UsuarioResponse>>>> Listar(CancellationToken cancellationToken)
    {
        var response = await _service.ListarUsuariosAsync(cancellationToken);
        return Ok(ApiResponse<IEnumerable<UsuarioResponse>>.SuccessResponse(response));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<UsuarioResponse?>>> ObtenerPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ApiResponse<UsuarioResponse?>.SuccessResponse(response));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<UsuarioResponse>>> Crear([FromBody] CrearUsuarioRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.CrearUsuarioAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.IdUsuario, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" },
            ApiResponse<UsuarioResponse>.SuccessResponse(response, "Usuario creado exitosamente"));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Actualizar(
        [FromRoute] int id,
        [FromBody] ActualizarUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        request.IdUsuario = id;
        var response = await _service.ActualizarUsuarioAsync(request, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/inactivar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Inactivar([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.InactivarUsuarioAsync(id, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/activar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Activar([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await _service.ActivarUsuarioAsync(id, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("{id:int}/cambiar-clave")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> CambiarClave(
        [FromRoute] int id,
        [FromBody] CambiarClaveUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.CambiarClaveAsync(id, request, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }
}
