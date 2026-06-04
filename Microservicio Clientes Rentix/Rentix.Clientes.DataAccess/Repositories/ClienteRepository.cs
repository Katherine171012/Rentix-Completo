using Microsoft.EntityFrameworkCore;
using Rentix.Clientes.DataAccess.Constants;
using Rentix.Clientes.DataAccess.Context;
using Rentix.Clientes.DataAccess.Entities;
using Rentix.Clientes.DataAccess.Repositories.Interfaces;

namespace Rentix.Clientes.DataAccess.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly RentixClientesDbContext _context;

    public ClienteRepository(RentixClientesDbContext context) => _context = context;

    public async Task<ClienteEntity?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default) =>
        await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.IdCliente == idCliente, cancellationToken);

    public async Task<ClienteEntity?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default)
    {
        var n = numeroIdentificacion.Trim();
        return await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.NumeroIdentificacion == n, cancellationToken);
    }

    public async Task<ClienteEntity?> ObtenerPorCorreoNormalizadoAsync(string correo, CancellationToken cancellationToken = default)
    {
        var c0 = correo.Trim().ToLowerInvariant();
        return await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Correo.ToLower() == c0, cancellationToken);
    }

    public async Task<ClienteEntity?> ObtenerParaActualizarAsync(int idCliente, CancellationToken cancellationToken = default) =>
        await _context.Clientes.FirstOrDefaultAsync(c => c.IdCliente == idCliente, cancellationToken);

    public async Task<List<ClienteEntity>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default)
    {
        var q = _context.Clientes.AsNoTracking();
        if (soloActivos)
            q = q.Where(c => c.Estado == ClienteEstados.Activo);

        q = inactivosAlFinal && !soloActivos
            ? q.OrderBy(c => c.Estado.ToUpper() == ClienteEstados.Activo ? 0 : 1).ThenBy(c => c.Apellidos).ThenBy(c => c.Nombres)
            : q.OrderBy(c => c.Apellidos).ThenBy(c => c.Nombres);

        return await q.ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<ClienteEntity> Items, long Total)> BuscarPaginadoAsync(ClienteListFilter f, CancellationToken cancellationToken = default)
    {
        var q = _context.Clientes.AsNoTracking();
        if (f.SoloActivos)
            q = q.Where(c => c.Estado == ClienteEstados.Activo);

        if (!string.IsNullOrWhiteSpace(f.Parametro))
        {
            var p = f.Parametro.Trim().ToLowerInvariant();
            q = q.Where(c =>
                c.Nombres.ToLower().Contains(p) ||
                (c.Apellidos != null && c.Apellidos.ToLower().Contains(p)) ||
                (c.RazonSocial != null && c.RazonSocial.ToLower().Contains(p)) ||
                c.NumeroIdentificacion.ToLower().Contains(p) ||
                c.Correo.ToLower().Contains(p) ||
                c.Telefono.ToLower().Contains(p));
        }

        if (!string.IsNullOrWhiteSpace(f.Nombres))
        {
            var n = f.Nombres.Trim().ToLowerInvariant();
            q = q.Where(c => c.Nombres.ToLower().Contains(n));
        }

        if (!string.IsNullOrWhiteSpace(f.Apellidos))
        {
            var a = f.Apellidos.Trim().ToLowerInvariant();
            q = q.Where(c => c.Apellidos != null && c.Apellidos.ToLower().Contains(a));
        }

        if (!string.IsNullOrWhiteSpace(f.NumeroIdentificacion))
        {
            var id = f.NumeroIdentificacion.Trim().ToLowerInvariant();
            q = q.Where(c => c.NumeroIdentificacion.ToLower().Contains(id));
        }

        if (!string.IsNullOrWhiteSpace(f.Correo))
        {
            var co = f.Correo.Trim().ToLowerInvariant();
            q = q.Where(c => c.Correo.ToLower().Contains(co));
        }

        if (!string.IsNullOrWhiteSpace(f.Estado))
            q = q.Where(c => c.Estado == f.Estado.Trim());

        if (f.InactivosAlFinal && !f.SoloActivos)
            q = q.OrderBy(c => c.Estado.ToUpper() == ClienteEstados.Activo ? 0 : 1).ThenBy(c => c.Apellidos).ThenBy(c => c.Nombres);
        else
            q = q.OrderBy(c => c.Apellidos).ThenBy(c => c.Nombres);

        var total = await q.LongCountAsync(cancellationToken);
        var page = Math.Max(f.PageNumber, 1);
        var size = Math.Max(f.PageSize, 1);
        var items = await q.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task<bool> ExisteCorreoCualquierEstadoAsync(string correo, int? excludeIdCliente, CancellationToken cancellationToken = default)
    {
        var normalized = correo.Trim();
        return await _context.Clientes
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(c =>
                c.Correo == normalized &&
                (!excludeIdCliente.HasValue || c.IdCliente != excludeIdCliente.Value),
                cancellationToken);
    }

    public async Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdCliente, CancellationToken cancellationToken = default)
    {
        var numero = numeroIdentificacion.Trim();
        return await _context.Clientes
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(c =>
                c.NumeroIdentificacion == numero &&
                (!excludeIdCliente.HasValue || c.IdCliente != excludeIdCliente.Value),
                cancellationToken);
    }

    public async Task InsertarAsync(ClienteEntity entity, CancellationToken cancellationToken = default) =>
        await _context.Clientes.AddAsync(entity, cancellationToken);
}
