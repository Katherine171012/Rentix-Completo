using Microsoft.EntityFrameworkCore;
using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataAccess.Context;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Repositories.Interfaces;

namespace Rentix.Catalogo.DataAccess.Repositories;

public class ExtraRepository : IExtraRepository
{
    private readonly RentixCatalogoDbContext _context;

    public ExtraRepository(RentixCatalogoDbContext context) => _context = context;

    public async Task<ExtraEntity?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default) =>
        await _context.Extras.AsNoTracking().FirstOrDefaultAsync(e => e.IdExtra == idExtra, cancellationToken);

    public async Task<ExtraEntity?> ObtenerParaActualizarAsync(int idExtra, CancellationToken cancellationToken = default) =>
        await _context.Extras.FirstOrDefaultAsync(e => e.IdExtra == idExtra, cancellationToken);

    public async Task<List<ExtraEntity>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default)
    {
        var q = _context.Extras.AsNoTracking();
        if (soloActivos)
            q = q.Where(e => e.EstadoExtra == CatalogoEstados.Activo);
        return await q.OrderBy(e => e.EstadoExtra).ThenBy(e => e.NombreExtra).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdExtra, CancellationToken cancellationToken = default)
    {
        var c0 = codigo.Trim().ToUpperInvariant();
        return await _context.Extras.AnyAsync(e =>
            (excludeIdExtra == null || e.IdExtra != excludeIdExtra) &&
            e.CodigoExtra.ToUpper() == c0, cancellationToken);
    }

    public async Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdExtra, CancellationToken cancellationToken = default)
    {
        var n = nombre.Trim();
        return await _context.Extras.AnyAsync(e =>
            (excludeIdExtra == null || e.IdExtra != excludeIdExtra) &&
            e.NombreExtra.ToLower() == n.ToLower(), cancellationToken);
    }

    public async Task InsertarAsync(ExtraEntity entity, CancellationToken cancellationToken = default) =>
        await _context.Extras.AddAsync(entity, cancellationToken);
}
