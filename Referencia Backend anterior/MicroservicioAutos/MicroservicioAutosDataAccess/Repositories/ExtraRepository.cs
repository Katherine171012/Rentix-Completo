using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class ExtraRepository : IExtraRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public ExtraRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<ExtraEntity?> ObtenerPorIdAsync(int idExtra)
        {
            return await _context.Extras
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdExtra == idExtra && !e.EsEliminado);
        }

        public async Task<ExtraEntity?> ObtenerPorCodigoAsync(string codigoExtra)
        {
            var c = codigoExtra.Trim();
            return await _context.Extras
                .AsNoTracking()
                .FirstOrDefaultAsync(e => !e.EsEliminado && e.CodigoExtra.ToLower() == c.ToLower());
        }

        public async Task<ExtraEntity?> ObtenerParaActualizarAsync(int idExtra)
        {
            return await _context.Extras
                .FirstOrDefaultAsync(e => e.IdExtra == idExtra && !e.EsEliminado);
        }

        public async Task<List<ExtraEntity>> ListarAsync(bool soloActivos = false)
        {
            var q = _context.Extras.AsNoTracking().Where(e => !e.EsEliminado);
            if (soloActivos)
                q = q.Where(e => e.EstadoExtra == CatalogoEstados.Activo);

            return await q
                .OrderBy(e => e.EstadoExtra)
                .ThenBy(e => e.NombreExtra)
                .ToListAsync();
        }

        public async Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdExtra)
        {
            var c = codigo.Trim();
            return await _context.Extras
                .AnyAsync(e =>
                    !e.EsEliminado &&
                    (excludeIdExtra == null || e.IdExtra != excludeIdExtra) &&
                    e.CodigoExtra.ToLower() == c.ToLower());
        }

        public async Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdExtra)
        {
            var n = nombre.Trim();
            return await _context.Extras
                .AnyAsync(e =>
                    !e.EsEliminado &&
                    (excludeIdExtra == null || e.IdExtra != excludeIdExtra) &&
                    e.NombreExtra.ToLower() == n.ToLower());
        }

        public async Task InsertarAsync(ExtraEntity extra)
        {
            await _context.Extras.AddAsync(extra);
        }

        public async Task EliminarAsync(int idExtra)
        {
            var extra = await _context.Extras
                .FirstOrDefaultAsync(e => e.IdExtra == idExtra);

            if (extra == null) return;

            extra.EsEliminado = true;
            extra.EstadoExtra = CatalogoEstados.Inactivo;
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
