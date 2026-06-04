using Microsoft.EntityFrameworkCore;
using Rentix.Catalogo.DataAccess.Context;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Repositories.Interfaces;

namespace Rentix.Catalogo.DataAccess.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly RentixCatalogoDbContext _context;

    public VehiculoRepository(RentixCatalogoDbContext context) => _context = context;

    public async Task<VehiculoEntity?> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default) =>
        await _context.Vehiculos
            .AsNoTracking()
            .Include(v => v.Marca)
            .Include(v => v.Categoria)
            .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo, cancellationToken);

    public async Task<VehiculoEntity?> ObtenerPorIdIgnorandoFiltroAsync(int idVehiculo, CancellationToken cancellationToken = default) =>
        await _context.Vehiculos
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(v => v.Marca)
            .Include(v => v.Categoria)
            .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo, cancellationToken);

    public async Task<VehiculoEntity?> ObtenerParaActualizarAsync(int idVehiculo, CancellationToken cancellationToken = default) =>
        await _context.Vehiculos
            .IgnoreQueryFilters()
            .Include(v => v.Marca)
            .Include(v => v.Categoria)
            .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo, cancellationToken);

    public async Task<List<VehiculoEntity>> ListarConRelacionesAsync(CancellationToken cancellationToken = default) =>
        await _context.Vehiculos
            .AsNoTracking()
            .Include(v => v.Marca)
            .Include(v => v.Categoria)
            .OrderBy(v => v.ModeloVehiculo)
            .ToListAsync(cancellationToken);

    public async Task<bool> ExistePlacaCualquierEstadoAsync(string placaVehiculo, int? excludeIdVehiculo, CancellationToken cancellationToken = default)
    {
        var placa = placaVehiculo.Trim().ToUpperInvariant();
        return await _context.Vehiculos
            .IgnoreQueryFilters()
            .AnyAsync(v =>
                v.PlacaVehiculo.ToUpper() == placa &&
                (excludeIdVehiculo == null || v.IdVehiculo != excludeIdVehiculo), cancellationToken);
    }

    public async Task<bool> ExisteCodigoInternoCualquierEstadoAsync(string codigoInterno, int? excludeIdVehiculo, CancellationToken cancellationToken = default)
    {
        var codigo = codigoInterno.Trim().ToUpperInvariant();
        return await _context.Vehiculos
            .IgnoreQueryFilters()
            .AnyAsync(v =>
                v.CodigoInternoVehiculo.ToUpper() == codigo &&
                (excludeIdVehiculo == null || v.IdVehiculo != excludeIdVehiculo), cancellationToken);
    }

    public async Task InsertarAsync(VehiculoEntity entity, CancellationToken cancellationToken = default) =>
        await _context.Vehiculos.AddAsync(entity, cancellationToken);
}
