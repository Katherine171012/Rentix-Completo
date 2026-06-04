using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Usuario;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioDataService _usuarioDataService;
        private readonly IUsuarioRolDataService _usuarioRolDataService;
        private readonly IPasswordHasherService _passwordHasherService;

        public UsuarioService(
            IUsuarioDataService usuarioDataService,
            IUsuarioRolDataService usuarioRolDataService,
            IPasswordHasherService passwordHasherService)
        {
            _usuarioDataService = usuarioDataService;
            _usuarioRolDataService = usuarioRolDataService;
            _passwordHasherService = passwordHasherService;
        }

        public async Task<UsuarioResponse> CrearUsuarioAsync(CrearUsuarioRequest request, CancellationToken cancellationToken = default)
        {
            var errors = UsuarioValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear usuario", errors);

            var usernameTrim = request.Username.Trim();
            var correoNorm = request.Correo.Trim().ToLowerInvariant();

            if (await _usuarioDataService.ObtenerPorUsernameIgnoreCaseAsync(usernameTrim, cancellationToken) != null)
                throw new ConflictException($"El nombre de usuario «{usernameTrim}» ya está en uso.");

            if (await _usuarioDataService.ObtenerPorCorreoIgnoreCaseAsync(correoNorm, cancellationToken) != null)
                throw new ConflictException($"El correo «{correoNorm}» ya está registrado.");

            var model = request.ToDataModel();
            model.Username = usernameTrim;
            model.Correo = correoNorm;

            var hashed = _passwordHasherService.HashPassword(request.Password);
            model.PasswordHash = hashed.PasswordHash;
            model.PasswordSalt = hashed.PasswordSalt;

            model.EstadoUsuario = string.IsNullOrWhiteSpace(model.EstadoUsuario) ? UsuarioEstados.Activo : model.EstadoUsuario;
            model.Activo = true;
            model.EsEliminado = false;
            model.FechaRegistroUtc = DateTime.UtcNow;
            model.UsuarioGuid = Guid.NewGuid();

            var result = await _usuarioDataService.CrearAsync(model, cancellationToken);
            return result.ToResponse();
        }

        public async Task<OperationResult> ActualizarUsuarioAsync(ActualizarUsuarioRequest request, CancellationToken cancellationToken = default)
        {
            var errors = UsuarioValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar usuario", errors);

            var usuario = await _usuarioDataService.ObtenerPorIdAsync(request.IdUsuario, cancellationToken);
            if (usuario == null) throw new NotFoundException($"Usuario con ID {request.IdUsuario} no encontrado.");

            var correoNorm = request.Correo.Trim().ToLowerInvariant();
            var otroConCorreo = await _usuarioDataService.ObtenerPorCorreoIgnoreCaseAsync(correoNorm, cancellationToken);
            if (otroConCorreo != null && otroConCorreo.IdUsuario != request.IdUsuario)
                throw new ConflictException($"El correo «{correoNorm}» ya está registrado en otro usuario.");

            var vaQuedarInactivo = !request.Activo ||
                string.Equals(request.EstadoUsuario, UsuarioEstados.Inactivo, StringComparison.OrdinalIgnoreCase);

            if (vaQuedarInactivo &&
                await _usuarioRolDataService.UsuarioTieneAsignacionActivaPorNombreRolAsync(
                    request.IdUsuario, RolesAplicacion.Admin, cancellationToken))
            {
                var otrosAdmins = await _usuarioRolDataService.ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
                    RolesAplicacion.Admin, null, request.IdUsuario, cancellationToken);
                if (otrosAdmins == 0)
                    return OperationResult.Fail("No se puede dejar al sistema sin al menos un usuario administrador activo.");
            }

            var model = request.ToDataModel();
            model.Correo = correoNorm;
            model.FechaModificacionUtc = DateTime.UtcNow;

            await _usuarioDataService.ActualizarAsync(model, cancellationToken);
            return OperationResult.Ok("Usuario actualizado exitosamente.");
        }

        public async Task<UsuarioResponse?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default)
        {
            var result = await _usuarioDataService.ObtenerPorIdAsync(idUsuario, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<UsuarioResponse>> ListarUsuariosAsync(CancellationToken cancellationToken = default)
        {
            var results = await _usuarioDataService.ListarAsync(cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<BusinessPagedResult<UsuarioResponse>> BuscarUsuariosAsync(UsuarioFiltroRequest filtro, CancellationToken cancellationToken = default)
        {
            var results = await _usuarioDataService.ListarAsync(cancellationToken);
            var query = results.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Username))
                query = query.Where(u => u.Username.Contains(filtro.Username, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.Correo))
                query = query.Where(u => u.Correo.Contains(filtro.Correo, StringComparison.OrdinalIgnoreCase));

            var total = query.Count();
            var items = query.Skip((filtro.PageNumber - 1) * filtro.PageSize).Take(filtro.PageSize).ToList();

            return new BusinessPagedResult<UsuarioResponse>
            {
                Items = items.Select(x => x.ToResponse()).ToList(),
                PageNumber = filtro.PageNumber,
                PageSize = filtro.PageSize,
                TotalRecords = total
            };
        }

        public async Task<OperationResult> InactivarUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
        {
            var usuario = await _usuarioDataService.ObtenerPorIdAsync(idUsuario, cancellationToken);
            if (usuario == null) throw new NotFoundException($"Usuario con ID {idUsuario} no encontrado.");

            if (usuario.EsEliminado || !usuario.Activo)
                return OperationResult.Fail("El usuario ya está inactivo.");

            if (await _usuarioRolDataService.UsuarioTieneAsignacionActivaPorNombreRolAsync(idUsuario, RolesAplicacion.Admin, cancellationToken))
            {
                var otrosAdmins = await _usuarioRolDataService.ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
                    RolesAplicacion.Admin, null, idUsuario, cancellationToken);
                if (otrosAdmins == 0)
                    return OperationResult.Fail("No se puede inactivar el último usuario administrador activo del sistema.");
            }

            await _usuarioDataService.EliminarLogicoAsync(idUsuario, cancellationToken);
            return OperationResult.Ok("Usuario inactivado correctamente.");
        }

        public async Task<OperationResult> ActivarUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
        {
            var usuario = await _usuarioDataService.ObtenerPorIdAsync(idUsuario, cancellationToken);
            if (usuario == null) throw new NotFoundException($"Usuario con ID {idUsuario} no encontrado.");

            if (!usuario.EsEliminado && usuario.Activo)
                return OperationResult.Fail("El usuario ya está activo.");

            await _usuarioDataService.ReactivarAsync(idUsuario, cancellationToken);
            return OperationResult.Ok("Usuario activado correctamente.");
        }

        public async Task<OperationResult> CambiarClaveAsync(int idUsuario, CambiarClaveUsuarioRequest request, CancellationToken cancellationToken = default)
        {
            var errors = UsuarioValidator.ValidarCambioClave(request);
            if (errors.Count > 0) throw new ValidationException("Error al cambiar clave", errors);

            var usuario = await _usuarioDataService.ObtenerPorIdAsync(idUsuario, cancellationToken);
            if (usuario == null) throw new NotFoundException($"Usuario con ID {idUsuario} no encontrado.");

            if (usuario.EsEliminado || !usuario.Activo)
                return OperationResult.Fail("No se puede cambiar la clave de un usuario inactivo.");

            var verifyActual = _passwordHasherService.VerifyPassword(
                password: request.ClaveActual,
                storedHash: usuario.PasswordHash,
                storedSalt: usuario.PasswordSalt);

            if (!verifyActual.Verified)
                throw new ValidationException("Error al cambiar clave", new[] { "La clave actual es incorrecta." });

            var hashed = _passwordHasherService.HashPassword(request.NuevaClave);
            await _usuarioDataService.ActualizarPasswordAsync(idUsuario, hashed.PasswordHash, hashed.PasswordSalt, request.ModificadoPorUsuario, cancellationToken);
            return OperationResult.Ok("Clave actualizada correctamente.");
        }
    }
}
