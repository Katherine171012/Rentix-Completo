using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class AuditoriaRepository : IAuditoriaRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public AuditoriaRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<AuditoriaEntity?> ObtenerPorIdAsync(long idAuditoria)
        {
            return await _context.Auditorias
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.IdAuditoria == idAuditoria);
        }

        public async Task<List<AuditoriaEntity>> ListarAsync()
        {
            return await _context.Auditorias
                .AsNoTracking()
                .OrderByDescending(a => a.FechaEventoUtc)
                .ToListAsync();
        }

        public async Task<List<AuditoriaEntity>> ListarPorTablaAsync(string tablaAfectada)
        {
            return await _context.Auditorias
                .AsNoTracking()
                .Where(a => a.TablaAfectada == tablaAfectada)
                .OrderByDescending(a => a.FechaEventoUtc)
                .ToListAsync();
        }

        public async Task<List<AuditoriaEntity>> ListarPorUsuarioAsync(string usuarioEjecutor)
        {
            return await _context.Auditorias
                .AsNoTracking()
                .Where(a => a.UsuarioEjecutor == usuarioEjecutor)
                .OrderByDescending(a => a.FechaEventoUtc)
                .ToListAsync();
        }

        public async Task InsertarAsync(AuditoriaEntity auditoria)
        {
            await _context.Auditorias.AddAsync(auditoria);
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
