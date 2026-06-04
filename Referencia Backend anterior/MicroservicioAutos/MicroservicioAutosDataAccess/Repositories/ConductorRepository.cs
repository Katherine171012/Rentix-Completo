using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class ConductorRepository : IConductorRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public ConductorRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        // ─── SIN TRACKING ──────────────────────────────────
        public async Task<ConductorEntity?> ObtenerPorIdAsync(int idConductor)
        {
            return await _context.Conductores
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdConductor == idConductor);
        }

        public async Task<ConductorEntity?> ObtenerPorLicenciaAsync(string numeroLicencia)
        {
            return await _context.Conductores
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.NumeroLicencia == numeroLicencia);
        }

        public async Task<ConductorEntity?> ObtenerPorIdentificacionAsync(string numeroIdentificacion)
        {
            return await _context.Conductores
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.NumeroIdentificacion == numeroIdentificacion);
        }

        public async Task<List<ConductorEntity>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = false)
        {
            var q = _context.Conductores.AsNoTracking().AsQueryable();

            if (soloActivos)
                q = q.Where(c => c.EstadoConductor == CatalogoEstados.Activo);

            q = inactivosAlFinal && !soloActivos
                ? q.OrderBy(c => c.EstadoConductor == CatalogoEstados.Inactivo ? 1 : 0)
                    .ThenBy(c => c.ConApellido1)
                    .ThenBy(c => c.ConNombre1)
                : q.OrderBy(c => c.ConApellido1).ThenBy(c => c.ConNombre1);

            return await q.ToListAsync();
        }

        public async Task<bool> ExisteCodigoConductorCualquierEstadoAsync(string codigoConductor)
        {
            var codigo = codigoConductor.Trim().ToUpperInvariant();
            return await _context.Conductores
                .IgnoreQueryFilters()
                .AnyAsync(c => c.CodigoConductor.ToUpper() == codigo);
        }

        public async Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdConductor)
        {
            var id = numeroIdentificacion.Trim().ToUpperInvariant();
            return await _context.Conductores
                .IgnoreQueryFilters()
                .AnyAsync(c =>
                    c.NumeroIdentificacion.ToUpper() == id &&
                    (excludeIdConductor == null || c.IdConductor != excludeIdConductor));
        }

        public async Task<bool> ExisteNumeroLicenciaCualquierEstadoAsync(string numeroLicencia, int? excludeIdConductor)
        {
            var lic = numeroLicencia.Trim().ToUpperInvariant();
            return await _context.Conductores
                .IgnoreQueryFilters()
                .AnyAsync(c =>
                    c.NumeroLicencia.ToUpper() == lic &&
                    (excludeIdConductor == null || c.IdConductor != excludeIdConductor));
        }

        // ─── CON TRACKING ──────────────────────────────────
        public async Task<ConductorEntity?> ObtenerParaActualizarAsync(int idConductor)
        {
            return await _context.Conductores
                .FirstOrDefaultAsync(c => c.IdConductor == idConductor);
        }

        // ─── COMANDOS ──────────────────────────────────────
        public async Task InsertarAsync(ConductorEntity conductor)
        {
            await _context.Conductores.AddAsync(conductor);
        }

        public async Task EliminarAsync(int idConductor)
        {
            var conductor = await _context.Conductores
                .FirstOrDefaultAsync(c => c.IdConductor == idConductor);

            if (conductor == null) return;

            conductor.EsEliminado = true;
            conductor.EstadoConductor = CatalogoEstados.Inactivo;
            conductor.FechaModificacionUtc = DateTime.UtcNow;
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
