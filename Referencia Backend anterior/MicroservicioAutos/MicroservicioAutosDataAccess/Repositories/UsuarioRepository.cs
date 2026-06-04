using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public UsuarioRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        // ─── SIN TRACKING ──────────────────────────────────
        public async Task<UsuarioAppEntity?> ObtenerPorIdAsync(int idUsuario)
        {
            return await _context.UsuariosApp
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        }

        public async Task<UsuarioAppEntity?> ObtenerPorUsernameAsync(string username)
        {
            return await _context.UsuariosApp
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<UsuarioAppEntity?> ObtenerPorUsernameIgnoreCaseAsync(string username)
        {
            var key = username.Trim();
            return await _context.UsuariosApp
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username.ToLower() == key.ToLower());
        }

        public async Task<UsuarioAppEntity?> ObtenerPorCorreoAsync(string correo)
        {
            return await _context.UsuariosApp
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Correo == correo);
        }

        public async Task<UsuarioAppEntity?> ObtenerPorCorreoIgnoreCaseAsync(string correo)
        {
            var key = correo.Trim().ToLowerInvariant();
            return await _context.UsuariosApp
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Correo.ToLower() == key);
        }

        public async Task<UsuarioAppEntity?> ObtenerPorIdClienteAsync(int idCliente)
        {
            return await _context.UsuariosApp
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.IdCliente == idCliente);
        }

        public async Task<List<UsuarioAppEntity>> ListarAsync()
        {
            return await _context.UsuariosApp
                .AsNoTracking()
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        // ─── CON TRACKING ──────────────────────────────────
        public async Task<UsuarioAppEntity?> ObtenerParaActualizarAsync(int idUsuario)
        {
            return await _context.UsuariosApp
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        }

        // ─── COMANDOS ──────────────────────────────────────
        public async Task InsertarAsync(UsuarioAppEntity usuario)
        {
            await _context.UsuariosApp.AddAsync(usuario);
        }

        public async Task EliminarAsync(int idUsuario)
        {
            var usuario = await _context.UsuariosApp
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

            if (usuario == null) return;

            usuario.EsEliminado = true;
            usuario.EstadoUsuario = UsuarioEstados.Inactivo;
            usuario.Activo = false;
            usuario.FechaModificacionUtc = DateTime.UtcNow;
        }

        public async Task ReactivarAsync(int idUsuario)
        {
            var usuario = await _context.UsuariosApp
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

            if (usuario == null) return;

            usuario.EsEliminado = false;
            usuario.EstadoUsuario = UsuarioEstados.Activo;
            usuario.Activo = true;
            usuario.FechaModificacionUtc = DateTime.UtcNow;
        }

        public async Task ActualizarPasswordAsync(int idUsuario, string passwordHash, string passwordSalt, string? modificadoPorUsuario)
        {
            var usuario = await _context.UsuariosApp
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

            if (usuario == null) return;

            usuario.PasswordHash = passwordHash;
            usuario.PasswordSalt = passwordSalt;
            usuario.ModificadoPorUsuario = modificadoPorUsuario;
            usuario.FechaModificacionUtc = DateTime.UtcNow;
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
