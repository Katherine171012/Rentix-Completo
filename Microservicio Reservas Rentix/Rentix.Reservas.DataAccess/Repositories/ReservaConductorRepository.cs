using Microsoft.EntityFrameworkCore;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataAccess.Context;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Repositories.Interfaces;

namespace Rentix.Reservas.DataAccess.Repositories;

public class ReservaConductorRepository : IReservaConductorRepository
{
    private readonly RentixReservasDbContext _context;

    public ReservaConductorRepository(RentixReservasDbContext context) => _context = context;

    public async Task<ReservaConductorEntity?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.ReservasConductores.AsNoTracking().FirstOrDefaultAsync(e => e.IdReservaConductor == id, cancellationToken);

    public async Task<ReservaConductorEntity?> ObtenerParaActualizarAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.ReservasConductores.FirstOrDefaultAsync(e => e.IdReservaConductor == id, cancellationToken);

    public async Task<List<ReservaConductorEntity>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default)
    {
        var q = _context.ReservasConductores.AsNoTracking();
        if (idReserva is not null)
            q = q.Where(e => e.IdReserva == idReserva);
        return await q.OrderBy(e => e.IdReservaConductor).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteReservaConductorAsync(int idReserva, int idConductor, int? excludeId, CancellationToken cancellationToken = default) =>
        await _context.ReservasConductores
            .IgnoreQueryFilters()
            .AnyAsync(e =>
                (excludeId == null || e.IdReservaConductor != excludeId) &&
                e.IdReserva == idReserva &&
                e.IdConductor == idConductor, cancellationToken);

    public async Task InsertarAsync(ReservaConductorEntity entity, CancellationToken cancellationToken = default) =>
        await _context.ReservasConductores.AddAsync(entity, cancellationToken);

    public async Task<ReservaConductorEntity?> ObtenerPrincipalActivoPorReservaAsync(int idReserva, CancellationToken cancellationToken = default) =>
        await _context.ReservasConductores.AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.IdReserva == idReserva &&
                e.EsPrincipal &&
                e.EstadoReservaConductor == ReservaConductorEstados.Activo, cancellationToken);
}
