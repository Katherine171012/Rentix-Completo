using Microsoft.EntityFrameworkCore;
using Rentix.Reservas.DataAccess.Context;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Repositories.Interfaces;

namespace Rentix.Reservas.DataAccess.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly RentixReservasDbContext _context;

    public FacturaRepository(RentixReservasDbContext context) => _context = context;

    public async Task<FacturaEntity?> ObtenerPorIdAsync(int idFactura, CancellationToken cancellationToken = default) =>
        await _context.Facturas.AsNoTracking().FirstOrDefaultAsync(f => f.IdFactura == idFactura, cancellationToken);

    public async Task<FacturaEntity?> ObtenerParaActualizarAsync(int idFactura, CancellationToken cancellationToken = default) =>
        await _context.Facturas.FirstOrDefaultAsync(f => f.IdFactura == idFactura, cancellationToken);

    public async Task<List<FacturaEntity>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default)
    {
        var q = _context.Facturas.AsNoTracking();
        if (idReserva is not null)
            q = q.Where(f => f.IdReserva == idReserva);
        return await q.OrderByDescending(f => f.FechaEmision).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteNumeroFacturaAsync(string numeroFactura, int? excludeIdFactura, CancellationToken cancellationToken = default)
    {
        var n0 = numeroFactura.Trim();
        return await _context.Facturas
            .IgnoreQueryFilters()
            .AnyAsync(f =>
                (excludeIdFactura == null || f.IdFactura != excludeIdFactura) &&
                f.NumeroFactura == n0, cancellationToken);
    }

    public async Task InsertarAsync(FacturaEntity entity, CancellationToken cancellationToken = default) =>
        await _context.Facturas.AddAsync(entity, cancellationToken);

    public async Task<List<FacturaEntity>> ListarPorClienteAsync(int idCliente, CancellationToken cancellationToken = default) =>
        await _context.Facturas.AsNoTracking()
            .Where(f => f.IdCliente == idCliente)
            .OrderByDescending(f => f.FechaEmision)
            .ToListAsync(cancellationToken);

    public async Task<FacturaEntity?> ObtenerPrimeraPorReservaAsync(int idReserva, CancellationToken cancellationToken = default) =>
        await _context.Facturas.AsNoTracking()
            .Where(f => f.IdReserva == idReserva)
            .OrderBy(f => f.IdFactura)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<(List<FacturaEntity> Items, long Total)> BuscarPaginadoAsync(
        int? idCliente,
        string? numero,
        string? estado,
        int? idReserva,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? creadoPorUsuario,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var q = _context.Facturas.AsNoTracking();
        if (idCliente is not null)
            q = q.Where(f => f.IdCliente == idCliente);
        if (!string.IsNullOrWhiteSpace(numero))
        {
            var n0 = numero.Trim();
            q = q.Where(f => f.NumeroFactura.Contains(n0));
        }

        if (!string.IsNullOrWhiteSpace(estado))
        {
            var e0 = estado.Trim();
            q = q.Where(f => f.Estado == e0);
        }

        if (idReserva is not null)
            q = q.Where(f => f.IdReserva == idReserva);
        if (fechaDesde is not null)
            q = q.Where(f => f.FechaEmision >= fechaDesde.Value);
        if (fechaHasta is not null)
            q = q.Where(f => f.FechaEmision <= fechaHasta.Value);
        if (!string.IsNullOrWhiteSpace(creadoPorUsuario))
        {
            var u0 = creadoPorUsuario.Trim();
            q = q.Where(f => f.CreadoPorUsuario == u0);
        }

        var total = await q.LongCountAsync(cancellationToken);
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 500);
        var items = await q
            .OrderByDescending(f => f.FechaEmision)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }
}
