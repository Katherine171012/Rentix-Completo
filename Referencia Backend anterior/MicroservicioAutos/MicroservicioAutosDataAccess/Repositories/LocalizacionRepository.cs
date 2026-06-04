using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class LocalizacionRepository : ILocalizacionRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public LocalizacionRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        // ─── SIN TRACKING ──────────────────────────────────
        public async Task<LocalizacionEntity?> ObtenerPorIdAsync(int idLocalizacion)
        {
            return await _context.Localizaciones
                .AsNoTracking()
                .Include(l => l.Ciudad)
                    .ThenInclude(c => c.Pais)
                .FirstOrDefaultAsync(l => l.IdLocalizacion == idLocalizacion);
        }

        public async Task<LocalizacionEntity?> ObtenerPorCodigoAsync(string codigoLocalizacion)
        {
            return await _context.Localizaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.CodigoLocalizacion == codigoLocalizacion);
        }

        public async Task<List<LocalizacionEntity>> ListarAsync(bool soloActivos = false)
        {
            var q = _context.Localizaciones
                .AsNoTracking()
                .Include(l => l.Ciudad)
                .AsQueryable();

            if (soloActivos)
                q = q.Where(l => l.EstadoLocalizacion == CatalogoEstados.Activo);

            return await q
                .OrderBy(l => l.NombreLocalizacion)
                .ToListAsync();
        }

        public async Task<bool> ExisteCodigoCualquierEstadoAsync(string codigoLocalizacion)
        {
            var codigo = codigoLocalizacion.Trim();
            return await _context.Localizaciones
                .IgnoreQueryFilters()
                .AnyAsync(l => l.CodigoLocalizacion == codigo);
        }

        // ─── CON TRACKING ──────────────────────────────────
        public async Task<LocalizacionEntity?> ObtenerParaActualizarAsync(int idLocalizacion)
        {
            return await _context.Localizaciones
                .FirstOrDefaultAsync(l => l.IdLocalizacion == idLocalizacion);
        }

        // ─── COMANDOS ──────────────────────────────────────
        public async Task InsertarAsync(LocalizacionEntity localizacion)
        {
            await _context.Localizaciones.AddAsync(localizacion);
        }

        public async Task EliminarAsync(int idLocalizacion)
        {
            var localizacion = await _context.Localizaciones
                .FirstOrDefaultAsync(l => l.IdLocalizacion == idLocalizacion);

            if (localizacion == null) return;

            localizacion.EsEliminado = true;
            localizacion.EstadoLocalizacion = "INA";
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
