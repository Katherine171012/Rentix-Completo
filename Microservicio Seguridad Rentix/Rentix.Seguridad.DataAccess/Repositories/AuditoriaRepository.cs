using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.DataAccess.Context;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Repositories.Interfaces;

namespace Rentix.Seguridad.DataAccess.Repositories;

public class AuditoriaRepository : IAuditoriaRepository
{
    private readonly RentixSeguridadDbContext _context;

    public AuditoriaRepository(RentixSeguridadDbContext context) => _context = context;

    public Task<AuditoriaEntity?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default) =>
        _context.Auditorias.AsNoTracking().FirstOrDefaultAsync(a => a.IdAuditoria == idAuditoria, cancellationToken);

    public Task<List<AuditoriaEntity>> ListarAsync(CancellationToken cancellationToken = default) =>
        _context.Auditorias.AsNoTracking().OrderByDescending(a => a.FechaEventoUtc).ToListAsync(cancellationToken);
}
