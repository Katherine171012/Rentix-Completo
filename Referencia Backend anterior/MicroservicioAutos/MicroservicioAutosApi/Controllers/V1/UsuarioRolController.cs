using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroservicioAutosApi.Models.Common;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.UsuarioRol;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosApi.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(Roles = RolesAplicacion.AdminCsv)]
    [Route("api/v{version:apiVersion}/usuarios-roles")]
    public class UsuarioRolController : ControllerBase
    {
        private readonly IUsuarioRolService _usuarioRolService;

        public UsuarioRolController(IUsuarioRolService usuarioRolService)
        {
            _usuarioRolService = usuarioRolService;
        }

        [HttpPost("asignar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Asignar([FromBody] AsignarRolUsuarioRequest request, CancellationToken cancellationToken)
        {
            var response = await _usuarioRolService.AsignarRolAsync(request, cancellationToken);
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpPost("quitar")]
        [ProducesResponseType(typeof(ApiResponse<OperationResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<OperationResult>>> Quitar([FromQuery] int idUsuarioRol, CancellationToken cancellationToken)
        {
            var response = await _usuarioRolService.QuitarRolAsync(idUsuarioRol, cancellationToken);
            if (!response.Success)
                return Conflict(new ApiErrorResponse(response.Message, response.Errors));
            return Ok(ApiResponse<OperationResult>.SuccessResponse(response, response.Message));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UsuarioRolResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<IEnumerable<UsuarioRolResponse>>>> Listar([FromQuery] int idUsuario, CancellationToken cancellationToken)
        {
            var response = await _usuarioRolService.ListarRolesPorUsuarioAsync(idUsuario, cancellationToken);
            return Ok(ApiResponse<IEnumerable<UsuarioRolResponse>>.SuccessResponse(response));
        }
    }
}
