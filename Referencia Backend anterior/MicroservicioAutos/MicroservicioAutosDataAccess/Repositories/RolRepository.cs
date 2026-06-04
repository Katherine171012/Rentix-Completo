using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public RolRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<RolEntity?> ObtenerPorIdAsync(int idRol)
        {
            return await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.IdRol == idRol);
        }

        public async Task<RolEntity?> ObtenerPorNombreAsync(string nombreRol)
        {
            return await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.NombreRol == nombreRol);
        }

        public async Task<RolEntity?> ObtenerActivoPorNombreNormalizadoAsync(string nombreRol)
        {
            var key = nombreRol.Trim().ToUpperInvariant();
            return await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.NombreRol.ToUpper() == key &&
                    r.Activo &&
                    r.EstadoRol.ToUpper() == CatalogoEstados.Activo);
        }

        public async Task<RolEntity?> ObtenerParaActualizarAsync(int idRol)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.IdRol == idRol);
        }

        public async Task<List<RolEntity>> ListarAsync()
        {
            return await _context.Roles
                .AsNoTracking()
                .OrderBy(r => r.NombreRol)
                .ToListAsync();
        }

        public async Task InsertarAsync(RolEntity rol)
        {
            await _context.Roles.AddAsync(rol);
        }

        public Task ActualizarAsync(RolEntity rol)
        {
            _context.Roles.Update(rol);
            return Task.CompletedTask;
        }

        public async Task EliminarLogicoAsync(int idRol)
        {
            var rol = await _context.Roles
                .FirstOrDefaultAsync(r => r.IdRol == idRol);

            if (rol == null) return;

            rol.EsEliminado = true;
            rol.EstadoRol = "INA";
            rol.Activo = false;
            rol.FechaModificacionUtc = DateTime.UtcNow;
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
