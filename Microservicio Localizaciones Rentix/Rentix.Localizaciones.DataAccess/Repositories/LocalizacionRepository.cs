using Microsoft.EntityFrameworkCore;
using Rentix.Localizaciones.DataAccess.Constants;
using Rentix.Localizaciones.DataAccess.Context;
using Rentix.Localizaciones.DataAccess.Entities;
using Rentix.Localizaciones.DataAccess.Repositories.Interfaces;

namespace Rentix.Localizaciones.DataAccess.Repositories;

public class LocalizacionRepository : ILocalizacionRepository
{
    private readonly RentixLocalizacionesDbContext _context;

    public LocalizacionRepository(RentixLocalizacionesDbContext context) => _context = context;

    public async Task<LocalizacionEntity?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default) =>
        await _context.Localizaciones
            .AsNoTracking()
            .Include(l => l.Ciudad)
            .FirstOrDefaultAsync(l => l.IdLocalizacion == idLocalizacion, cancellationToken);

    public async Task<LocalizacionEntity?> ObtenerPorCodigoAsync(string codigoLocalizacion, CancellationToken cancellationToken = default)
    {
        var codigo = codigoLocalizacion.Trim();
        return await _context.Localizaciones
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.CodigoLocalizacion == codigo, cancellationToken);
    }

    public async Task<List<LocalizacionEntity>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
    {
        IQueryable<LocalizacionEntity> q = _context.Localizaciones.AsNoTracking();

        if (soloActivos)
            q = q.Where(l => l.EstadoLocalizacion == CatalogoEstados.Activo);

        return await q
            .Include(l => l.Ciudad)
            .OrderBy(l => l.NombreLocalizacion)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<LocalizacionEntity> Items, long Total)> BuscarPaginadoAsync(
        int? idCiudad,
        bool soloActivos,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var q = _context.Localizaciones.AsNoTracking();

        if (soloActivos)
            q = q.Where(l => l.EstadoLocalizacion == CatalogoEstados.Activo);

        if (idCiudad.HasValue)
            q = q.Where(l => l.IdCiudad == idCiudad.Value);

        var total = await q.LongCountAsync(cancellationToken);
        var page = Math.Max(pageNumber, 1);
        var size = Math.Max(pageSize, 1);
        var items = await q
            .Include(l => l.Ciudad)
            .OrderBy(l => l.NombreLocalizacion)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<bool> ExisteCodigoCualquierEstadoAsync(string codigoLocalizacion, CancellationToken cancellationToken = default)
    {
        var codigo = codigoLocalizacion.Trim();
        return await _context.Localizaciones
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(l => l.CodigoLocalizacion == codigo, cancellationToken);
    }

    public async Task<LocalizacionEntity?> ObtenerParaActualizarAsync(int idLocalizacion, CancellationToken cancellationToken = default) =>
        await _context.Localizaciones.FirstOrDefaultAsync(l => l.IdLocalizacion == idLocalizacion, cancellationToken);

    public async Task InsertarAsync(LocalizacionEntity localizacion, CancellationToken cancellationToken = default) =>
        await _context.Localizaciones.AddAsync(localizacion, cancellationToken);

    public async Task EliminarAsync(int idLocalizacion, CancellationToken cancellationToken = default)
    {
        var localizacion = await _context.Localizaciones
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.IdLocalizacion == idLocalizacion, cancellationToken);

        if (localizacion == null)
            return;

        localizacion.EsEliminado = true;
        localizacion.EstadoLocalizacion = CatalogoEstados.Inactivo;
    }
}
