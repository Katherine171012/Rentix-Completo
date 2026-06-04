using Microsoft.EntityFrameworkCore;
using Rentix.Reservas.DataAccess.Context;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Repositories.Interfaces;

namespace Rentix.Reservas.DataAccess.Repositories;

public class ReservaExtraRepository : IReservaExtraRepository
{
    private readonly RentixReservasDbContext _context;

    public ReservaExtraRepository(RentixReservasDbContext context) => _context = context;

    public async Task<ReservaExtraEntity?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.ReservasExtras.AsNoTracking().FirstOrDefaultAsync(e => e.IdReservaExtra == id, cancellationToken);

    public async Task<ReservaExtraEntity?> ObtenerParaActualizarAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.ReservasExtras.FirstOrDefaultAsync(e => e.IdReservaExtra == id, cancellationToken);

    public async Task<List<ReservaExtraEntity>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default)
    {
        var q = _context.ReservasExtras.AsNoTracking();
        if (idReserva is not null)
            q = q.Where(e => e.IdReserva == idReserva);
        return await q.OrderBy(e => e.IdReservaExtra).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteReservaExtraAsync(int idReserva, int idExtra, int? excludeId, CancellationToken cancellationToken = default) =>
        await _context.ReservasExtras
            .IgnoreQueryFilters()
            .AnyAsync(e =>
                (excludeId == null || e.IdReservaExtra != excludeId) &&
                e.IdReserva == idReserva &&
                e.IdExtra == idExtra, cancellationToken);

    public async Task InsertarAsync(ReservaExtraEntity entity, CancellationToken cancellationToken = default) =>
        await _context.ReservasExtras.AddAsync(entity, cancellationToken);
}
