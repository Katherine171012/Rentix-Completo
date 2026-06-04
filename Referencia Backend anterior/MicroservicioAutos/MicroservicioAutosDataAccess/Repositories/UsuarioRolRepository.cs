using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class UsuarioRolRepository : IUsuarioRolRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public UsuarioRolRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<UsuarioRolEntity?> ObtenerPorIdAsync(int idUsuarioRol)
        {
            return await _context.UsuariosRoles
                .AsNoTracking()
                .Include(ur => ur.Usuario)
                .Include(ur => ur.Rol)
                .FirstOrDefaultAsync(ur => ur.IdUsuarioRol == idUsuarioRol);
        }

        public async Task<List<UsuarioRolEntity>> ListarPorUsuarioAsync(int idUsuario)
        {
            return await _context.UsuariosRoles
                .AsNoTracking()
                .Include(ur => ur.Rol)
                .Where(ur => ur.IdUsuario == idUsuario)
                .ToListAsync();
        }

        public async Task<List<UsuarioRolEntity>> ListarPorRolAsync(int idRol)
        {
            return await _context.UsuariosRoles
                .AsNoTracking()
                .Include(ur => ur.Usuario)
                .Where(ur => ur.IdRol == idRol)
                .ToListAsync();
        }

        public async Task InsertarAsync(UsuarioRolEntity usuarioRol)
        {
            await _context.UsuariosRoles.AddAsync(usuarioRol);
        }

        public async Task EliminarAsync(int idUsuarioRol)
        {
            var usuarioRol = await _context.UsuariosRoles
                .FirstOrDefaultAsync(ur => ur.IdUsuarioRol == idUsuarioRol);

            if (usuarioRol == null) return;

            _context.UsuariosRoles.Remove(usuarioRol);
        }

        public async Task<int> ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
            string nombreRolNormalizado,
            int? excluirIdUsuarioRol,
            int? excluirIdUsuario)
        {
            var rol = nombreRolNormalizado.Trim().ToUpperInvariant();
            var query = _context.UsuariosRoles
                .AsNoTracking()
                .Where(ur => ur.Activo && !ur.EsEliminado)
                .Where(ur => ur.Usuario.Activo && !ur.Usuario.EsEliminado)
                .Where(ur => ur.Rol.NombreRol.ToUpper() == rol);

            if (excluirIdUsuarioRol.HasValue)
                query = query.Where(ur => ur.IdUsuarioRol != excluirIdUsuarioRol.Value);
            if (excluirIdUsuario.HasValue)
                query = query.Where(ur => ur.IdUsuario != excluirIdUsuario.Value);

            return await query.Select(ur => ur.IdUsuario).Distinct().CountAsync();
        }

        public async Task<bool> UsuarioTieneAsignacionActivaPorNombreRolAsync(int idUsuario, string nombreRolNormalizado)
        {
            var rol = nombreRolNormalizado.Trim().ToUpperInvariant();
            return await _context.UsuariosRoles
                .AsNoTracking()
                .AnyAsync(ur =>
                    ur.IdUsuario == idUsuario
                    && ur.Activo
                    && !ur.EsEliminado
                    && ur.Usuario.Activo
                    && !ur.Usuario.EsEliminado
                    && ur.Rol.NombreRol.ToUpper() == rol);
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
