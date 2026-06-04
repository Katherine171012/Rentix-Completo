using Microsoft.EntityFrameworkCore;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataAccess.Context;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Repositories.Interfaces;

namespace Rentix.Reservas.DataAccess.Repositories;

public class ReservaRepository : IReservaRepository
{
    private readonly RentixReservasDbContext _context;

    public ReservaRepository(RentixReservasDbContext context) => _context = context;

    public async Task<ReservaEntity?> ObtenerPorIdAsync(int idReserva, CancellationToken cancellationToken = default) =>
        await _context.Reservas.AsNoTracking().FirstOrDefaultAsync(r => r.IdReserva == idReserva, cancellationToken);

    public async Task<ReservaEntity?> ObtenerParaActualizarAsync(int idReserva, CancellationToken cancellationToken = default) =>
        await _context.Reservas.FirstOrDefaultAsync(r => r.IdReserva == idReserva, cancellationToken);

    public async Task<List<ReservaEntity>> ListarAsync(bool soloActivas, CancellationToken cancellationToken = default)
    {
        var q = _context.Reservas.AsNoTracking();
        if (soloActivas)
            q = q.Where(r => r.EstadoReserva == ReservaEstados.Pendiente || r.EstadoReserva == ReservaEstados.Confirmada);
        return await q.OrderByDescending(r => r.FechaReservaUtc).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteCodigoReservaAsync(string codigoReserva, int? excludeIdReserva, CancellationToken cancellationToken = default)
    {
        var c0 = codigoReserva.Trim();
        return await _context.Reservas
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(r =>
                r.CodigoReserva == c0 &&
                (!excludeIdReserva.HasValue || r.IdReserva != excludeIdReserva.Value),
                cancellationToken);
    }

    public async Task<ReservaEntity?> ObtenerPorCodigoAsync(string codigoReserva, CancellationToken cancellationToken = default)
    {
        var c0 = codigoReserva.Trim();
        return await _context.Reservas.AsNoTracking()
            .FirstOrDefaultAsync(r => r.CodigoReserva == c0 && !r.EsEliminado, cancellationToken);
    }

    public async Task<List<ReservaEntity>> ListarPorVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default) =>
        await _context.Reservas.AsNoTracking()
            .Where(r => r.IdVehiculo == idVehiculo && !r.EsEliminado)
            .ToListAsync(cancellationToken);

    public async Task<bool> ExisteSolapeVehiculoAsync(
        int idVehiculo,
        DateTime fechaInicio,
        DateTime fechaFin,
        int? excluirIdReserva,
        CancellationToken cancellationToken = default)
    {
        return await _context.Reservas
            .AsNoTracking()
            .Where(r => r.IdVehiculo == idVehiculo && !r.EsEliminado)
            .Where(r => !excluirIdReserva.HasValue || r.IdReserva != excluirIdReserva.Value)
            .Where(r =>
                r.EstadoReserva == ReservaEstados.Pendiente ||
                r.EstadoReserva == ReservaEstados.Confirmada ||
                r.EstadoReserva == ReservaEstados.Emitida)
            .AnyAsync(
                r => fechaInicio < r.FechaFin && fechaFin > r.FechaInicio,
                cancellationToken);
    }

    public async Task<int> ContarCodigosConPrefijoAsync(string prefijo, CancellationToken cancellationToken = default)
    {
        var p0 = prefijo.Trim();
        return await _context.Reservas
            .IgnoreQueryFilters()
            .CountAsync(r => r.CodigoReserva.StartsWith(p0), cancellationToken);
    }

    public async Task InsertarAsync(ReservaEntity entity, CancellationToken cancellationToken = default) =>
        await _context.Reservas.AddAsync(entity, cancellationToken);

    public async Task<(List<ReservaEntity> Items, long Total)> BuscarPaginadoAsync(
        int? idCliente,
        int? idVehiculo,
        string? estado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? creadoPorUsuario,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var q = _context.Reservas.AsNoTracking();
        if (idCliente is not null)
            q = q.Where(r => r.IdCliente == idCliente);
        if (idVehiculo is not null)
            q = q.Where(r => r.IdVehiculo == idVehiculo);
        if (!string.IsNullOrWhiteSpace(estado))
        {
            var e0 = estado.Trim();
            q = q.Where(r => r.EstadoReserva == e0);
        }

        if (fechaDesde is not null)
            q = q.Where(r => r.FechaInicio >= fechaDesde.Value);
        if (fechaHasta is not null)
            q = q.Where(r => r.FechaFin <= fechaHasta.Value);
        if (!string.IsNullOrWhiteSpace(creadoPorUsuario))
        {
            var u0 = creadoPorUsuario.Trim();
            q = q.Where(r => r.CreadoPorUsuario == u0);
        }

        var total = await q.LongCountAsync(cancellationToken);
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 500);
        var items = await q
            .OrderByDescending(r => r.FechaReservaUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }
}
