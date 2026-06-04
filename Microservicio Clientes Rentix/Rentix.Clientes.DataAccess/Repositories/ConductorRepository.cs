using Microsoft.EntityFrameworkCore;
using Rentix.Clientes.DataAccess.Constants;
using Rentix.Clientes.DataAccess.Context;
using Rentix.Clientes.DataAccess.Entities;
using Rentix.Clientes.DataAccess.Repositories.Interfaces;

namespace Rentix.Clientes.DataAccess.Repositories;

public class ConductorRepository : IConductorRepository
{
    private readonly RentixClientesDbContext _context;

    public ConductorRepository(RentixClientesDbContext context) => _context = context;

    public async Task<ConductorEntity?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default) =>
        await _context.Conductores.AsNoTracking().FirstOrDefaultAsync(c => c.IdConductor == idConductor, cancellationToken);

    public async Task<ConductorEntity?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default)
    {
        var n = numeroIdentificacion.Trim().ToUpperInvariant();
        return await _context.Conductores.AsNoTracking()
            .FirstOrDefaultAsync(c => c.NumeroIdentificacion.ToUpper() == n, cancellationToken);
    }

    public async Task<ConductorEntity?> ObtenerPorLicenciaAsync(string numeroLicencia, CancellationToken cancellationToken = default)
    {
        var n = numeroLicencia.Trim().ToUpperInvariant();
        return await _context.Conductores.AsNoTracking()
            .FirstOrDefaultAsync(c => c.NumeroLicencia.ToUpper() == n, cancellationToken);
    }

    public async Task<ConductorEntity?> ObtenerParaActualizarAsync(int idConductor, CancellationToken cancellationToken = default) =>
        await _context.Conductores.FirstOrDefaultAsync(c => c.IdConductor == idConductor, cancellationToken);

    public async Task<List<ConductorEntity>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default)
    {
        var q = _context.Conductores.AsNoTracking();
        if (soloActivos)
            q = q.Where(c => c.EstadoConductor == ClienteEstados.Activo);

        q = inactivosAlFinal && !soloActivos
            ? q.OrderBy(c => c.EstadoConductor.ToUpper() == ClienteEstados.Activo ? 0 : 1).ThenBy(c => c.ConApellido1).ThenBy(c => c.ConNombre1)
            : q.OrderBy(c => c.ConApellido1).ThenBy(c => c.ConNombre1);

        return await q.ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<ConductorEntity> Items, long Total)> BuscarPaginadoAsync(ConductorListFilter f, CancellationToken cancellationToken = default)
    {
        var q = _context.Conductores.AsNoTracking();
        if (f.SoloActivos)
            q = q.Where(c => c.EstadoConductor == ClienteEstados.Activo);

        if (!string.IsNullOrWhiteSpace(f.Parametro))
        {
            var p = f.Parametro.Trim().ToLowerInvariant();
            q = q.Where(c =>
                c.ConNombre1.ToLower().Contains(p) ||
                (c.ConNombre2 != null && c.ConNombre2.ToLower().Contains(p)) ||
                c.ConApellido1.ToLower().Contains(p) ||
                (c.ConApellido2 != null && c.ConApellido2.ToLower().Contains(p)) ||
                c.NumeroIdentificacion.ToLower().Contains(p) ||
                c.NumeroLicencia.ToLower().Contains(p) ||
                c.ConCorreo.ToLower().Contains(p));
        }

        if (!string.IsNullOrWhiteSpace(f.Nombre))
        {
            var n = f.Nombre.Trim().ToLowerInvariant();
            q = q.Where(c => c.ConNombre1.ToLower().Contains(n) || c.ConApellido1.ToLower().Contains(n));
        }

        if (!string.IsNullOrWhiteSpace(f.TipoIdentificacion))
            q = q.Where(c => c.TipoIdentificacion == f.TipoIdentificacion.Trim());

        if (!string.IsNullOrWhiteSpace(f.NumeroIdentificacion))
        {
            var id = f.NumeroIdentificacion.Trim().ToLowerInvariant();
            q = q.Where(c => c.NumeroIdentificacion.ToLower().Contains(id));
        }

        if (!string.IsNullOrWhiteSpace(f.NumeroLicencia))
        {
            var lic = f.NumeroLicencia.Trim().ToLowerInvariant();
            q = q.Where(c => c.NumeroLicencia.ToLower().Contains(lic));
        }

        if (!string.IsNullOrWhiteSpace(f.EstadoConductor))
            q = q.Where(c => c.EstadoConductor == f.EstadoConductor.Trim());

        if (f.InactivosAlFinal && !f.SoloActivos)
            q = q.OrderBy(c => c.EstadoConductor.ToUpper() == ClienteEstados.Activo ? 0 : 1).ThenBy(c => c.ConApellido1).ThenBy(c => c.ConNombre1);
        else
            q = q.OrderBy(c => c.ConApellido1).ThenBy(c => c.ConNombre1);

        var total = await q.LongCountAsync(cancellationToken);
        var page = Math.Max(f.PageNumber, 1);
        var size = Math.Max(f.PageSize, 1);
        var items = await q.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task<bool> ExisteCodigoCualquierEstadoAsync(string codigo, int? excludeIdConductor, CancellationToken cancellationToken = default)
    {
        var c0 = codigo.Trim().ToUpperInvariant();
        return await _context.Conductores
            .IgnoreQueryFilters()
            .AnyAsync(c =>
                (excludeIdConductor == null || c.IdConductor != excludeIdConductor) &&
                c.CodigoConductor.ToUpper() == c0, cancellationToken);
    }

    public async Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdConductor, CancellationToken cancellationToken = default)
    {
        var n0 = numeroIdentificacion.Trim();
        return await _context.Conductores
            .IgnoreQueryFilters()
            .AnyAsync(c =>
                (excludeIdConductor == null || c.IdConductor != excludeIdConductor) &&
                c.NumeroIdentificacion == n0, cancellationToken);
    }

    public async Task<bool> ExisteNumeroLicenciaCualquierEstadoAsync(string numeroLicencia, int? excludeIdConductor, CancellationToken cancellationToken = default)
    {
        var n0 = numeroLicencia.Trim();
        return await _context.Conductores
            .IgnoreQueryFilters()
            .AnyAsync(c =>
                (excludeIdConductor == null || c.IdConductor != excludeIdConductor) &&
                c.NumeroLicencia == n0, cancellationToken);
    }

    public async Task InsertarAsync(ConductorEntity entity, CancellationToken cancellationToken = default) =>
        await _context.Conductores.AddAsync(entity, cancellationToken);
}
