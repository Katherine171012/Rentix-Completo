using Microsoft.EntityFrameworkCore;
using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataAccess.Context;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Repositories.Interfaces;

namespace Rentix.Catalogo.DataAccess.Repositories;

public class CategoriaVehiculoRepository : ICategoriaVehiculoRepository
{
    private readonly RentixCatalogoDbContext _context;

    public CategoriaVehiculoRepository(RentixCatalogoDbContext context) => _context = context;

    public async Task<CategoriaVehiculoEntity?> ObtenerPorIdAsync(int idCategoria, CancellationToken cancellationToken = default) =>
        await _context.CategoriasVehiculos.AsNoTracking().FirstOrDefaultAsync(c => c.IdCategoria == idCategoria, cancellationToken);

    public async Task<CategoriaVehiculoEntity?> ObtenerParaActualizarAsync(int idCategoria, CancellationToken cancellationToken = default) =>
        await _context.CategoriasVehiculos.FirstOrDefaultAsync(c => c.IdCategoria == idCategoria, cancellationToken);

    public async Task<List<CategoriaVehiculoEntity>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default)
    {
        var q = _context.CategoriasVehiculos.AsNoTracking();
        if (soloActivos)
            q = q.Where(c => c.EstadoCategoria == CatalogoEstados.Activo);
        return await q.OrderBy(c => c.EstadoCategoria).ThenBy(c => c.NombreCategoria).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdCategoria, CancellationToken cancellationToken = default)
    {
        var n = nombre.Trim();
        return await _context.CategoriasVehiculos.AnyAsync(c =>
            (excludeIdCategoria == null || c.IdCategoria != excludeIdCategoria) &&
            c.NombreCategoria.ToLower() == n.ToLower(), cancellationToken);
    }

    public async Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdCategoria, CancellationToken cancellationToken = default)
    {
        var c0 = codigo.Trim().ToUpperInvariant();
        return await _context.CategoriasVehiculos.AnyAsync(c =>
            (excludeIdCategoria == null || c.IdCategoria != excludeIdCategoria) &&
            c.CodigoCategoria.ToUpper() == c0, cancellationToken);
    }

    public async Task<int> ContarVehiculosNoInactivosPorCategoriaAsync(int idCategoria, CancellationToken cancellationToken = default) =>
        await _context.Vehiculos.CountAsync(v =>
            v.IdCategoria == idCategoria &&
            v.EstadoVehiculo != VehiculoEstados.Inactivo, cancellationToken);

    public async Task InsertarAsync(CategoriaVehiculoEntity entity, CancellationToken cancellationToken = default) =>
        await _context.CategoriasVehiculos.AddAsync(entity, cancellationToken);
}
