using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.UsuarioRol;
using Rentix.Seguridad.Business.Exceptions;
using Rentix.Seguridad.Business.Interfaces;
using Rentix.Seguridad.Business.Mappers;
using Rentix.Seguridad.Business.Validators;
using Rentix.Seguridad.DataAccess.Constants;
using Rentix.Seguridad.DataManagement.Interfaces;

namespace Rentix.Seguridad.Business.Services;

public class UsuarioRolService : IUsuarioRolService
{
    private readonly IUsuarioRolDataService _usuarioRolDataService;
    private readonly IUsuarioDataService _usuarioDataService;
    private readonly IRolDataService _rolDataService;

    public UsuarioRolService(
        IUsuarioRolDataService usuarioRolDataService,
        IUsuarioDataService usuarioDataService,
        IRolDataService rolDataService)
    {
        _usuarioRolDataService = usuarioRolDataService;
        _usuarioDataService = usuarioDataService;
        _rolDataService = rolDataService;
    }

    public async Task<OperationResult> AsignarRolAsync(AsignarRolUsuarioRequest request, CancellationToken cancellationToken = default)
    {
        var errors = UsuarioRolValidator.ValidarAsignacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error en asignación de rol", errors);

        var usuario = await _usuarioDataService.ObtenerPorIdAsync(request.IdUsuario, cancellationToken);
        if (usuario == null)
            throw new NotFoundException("Usuario no encontrado.");
        if (!usuario.Activo || usuario.EsEliminado)
            throw new ValidationException("No se pueden asignar roles a un usuario inactivo.", new[] { "El usuario debe estar activo." });

        var rol = await _rolDataService.ObtenerPorIdAsync(request.IdRol, cancellationToken);
        if (rol == null)
            throw new NotFoundException("Rol no encontrado.");
        if (!rol.Activo || rol.EsEliminado)
            throw new ValidationException("No se puede asignar un rol inactivo.", new[] { "Seleccione un rol activo del catálogo." });

        var rolesActuales = await _usuarioRolDataService.ListarPorUsuarioAsync(request.IdUsuario, cancellationToken);
        if (rolesActuales.Any(r => r.IdRol == request.IdRol && r.Activo && !r.EsEliminado))
            throw new ConflictException("El usuario ya tiene asignado este rol.");

        var model = request.ToDataModel();
        await _usuarioRolDataService.CrearAsync(model, cancellationToken);
        return OperationResult.Ok("Rol asignado correctamente.");
    }

    public async Task<OperationResult> QuitarRolAsync(int idUsuarioRol, CancellationToken cancellationToken = default)
    {
        var errors = UsuarioRolValidator.ValidarEliminacion(idUsuarioRol);
        if (errors.Count > 0)
            throw new ValidationException("ID de relación inválido", errors);

        var ur = await _usuarioRolDataService.ObtenerPorIdAsync(idUsuarioRol, cancellationToken);
        if (ur == null)
            throw new NotFoundException($"La asignación de rol {idUsuarioRol} no existe.");

        var esRolAdmin = string.Equals(ur.NombreRol?.Trim(), RolesAplicacion.Admin, StringComparison.OrdinalIgnoreCase);
        var asignacionVigente = ur.Activo && !ur.EsEliminado;
        var usuario = await _usuarioDataService.ObtenerPorIdAsync(ur.IdUsuario, cancellationToken);
        var usuarioCuentaActiva = usuario != null && usuario.Activo && !usuario.EsEliminado;

        if (esRolAdmin && asignacionVigente && usuarioCuentaActiva)
        {
            var restantes = await _usuarioRolDataService.ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
                RolesAplicacion.Admin, idUsuarioRol, null, cancellationToken);
            if (restantes == 0)
                return OperationResult.Fail("No se puede revocar el último rol de administrador activo del sistema.");
        }

        await _usuarioRolDataService.EliminarAsync(idUsuarioRol, cancellationToken);
        return OperationResult.Ok("Rol removido correctamente.");
    }

    public async Task<IEnumerable<UsuarioRolResponse>> ListarRolesPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var list = await _usuarioRolDataService.ListarPorUsuarioAsync(idUsuario, cancellationToken);
        return list.Select(x => x.ToResponse());
    }
}
