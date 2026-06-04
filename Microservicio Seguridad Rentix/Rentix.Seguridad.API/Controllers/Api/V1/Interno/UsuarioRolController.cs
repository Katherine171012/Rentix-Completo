using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rentix.Seguridad.API.Models.Common;
using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.UsuarioRol;
using Rentix.Seguridad.Business.Interfaces;
using Rentix.Seguridad.DataAccess.Constants;

namespace Rentix.Seguridad.API.Controllers.Api.V1.Interno;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = RolesAplicacion.AdminCsv)]
[Route("api/v{version:apiVersion}/interno/usuarios-roles")]
public class UsuarioRolController : ControllerBase
{
    private readonly IUsuarioRolService _service;

    public UsuarioRolController(IUsuarioRolService service) => _service = service;

    [HttpPost("asignar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Asignar(
        [FromBody] AsignarRolUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _service.AsignarRolAsync(request, cancellationToken);
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpPost("quitar")]
    [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<OperationResult>>> Quitar(
        [FromQuery] int idUsuarioRol,
        CancellationToken cancellationToken)
    {
        var response = await _service.QuitarRolAsync(idUsuarioRol, cancellationToken);
        if (!response.Success)
            return Conflict(new ApiErrorResponse(response.Message, response.Errors));
        return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UsuarioRolResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<UsuarioRolResponse>>>> Listar(
        [FromQuery] int idUsuario,
        CancellationToken cancellationToken)
    {
        var response = await _service.ListarRolesPorUsuarioAsync(idUsuario, cancellationToken);
        return Ok(ApiResponse<IEnumerable<UsuarioRolResponse>>.SuccessResponse(response));
    }
}
