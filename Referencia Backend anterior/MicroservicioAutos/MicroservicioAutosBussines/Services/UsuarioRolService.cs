using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.UsuarioRol;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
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
            if (errors.Count > 0) throw new ValidationException("Error en asignación de rol", errors);

            var usuario = await _usuarioDataService.ObtenerPorIdAsync(request.IdUsuario, cancellationToken);
            if (usuario == null) throw new NotFoundException("Usuario no encontrado.");
            if (!usuario.Activo || usuario.EsEliminado)
                throw new ValidationException("No se pueden asignar roles a un usuario inactivo.", new[] { "El usuario debe estar activo." });

            var rol = await _rolDataService.ObtenerPorIdAsync(request.IdRol, cancellationToken);
            if (rol == null) throw new NotFoundException("Rol no encontrado.");
            if (!rol.Activo || rol.EsEliminado)
                throw new ValidationException("No se puede asignar un rol inactivo.", new[] { "Seleccione un rol activo del catálogo." });

            var rolesActuales = await _usuarioRolDataService.ListarPorUsuarioAsync(request.IdUsuario, cancellationToken);
            if (rolesActuales.Any(r => r.IdRol == request.IdRol && r.Activo && !r.EsEliminado))
                throw new ConflictException("El usuario ya tiene asignado este rol.");

            await _usuarioRolDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Rol asignado correctamente.");
        }

        public async Task<OperationResult> QuitarRolAsync(int idUsuarioRol, CancellationToken cancellationToken = default)
        {
            var errors = UsuarioRolValidator.ValidarEliminacion(idUsuarioRol);
            if (errors.Count > 0) throw new ValidationException("ID de relación inválido", errors);

            var ur = await _usuarioRolDataService.ObtenerPorIdAsync(idUsuarioRol, cancellationToken);
            if (ur == null) throw new NotFoundException($"La asignación de rol {idUsuarioRol} no existe.");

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
            var results = await _usuarioRolDataService.ListarPorUsuarioAsync(idUsuario, cancellationToken);
            return results.Select(x => x.ToResponse());
        }
    }
}
