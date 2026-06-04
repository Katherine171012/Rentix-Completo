using Microsoft.EntityFrameworkCore;
using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataAccess.Context;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Repositories.Interfaces;

namespace Rentix.Catalogo.DataAccess.Repositories;

public class MarcaVehiculoRepository : IMarcaVehiculoRepository
{
    private readonly RentixCatalogoDbContext _context;

    public MarcaVehiculoRepository(RentixCatalogoDbContext context) => _context = context;

    public async Task<MarcaVehiculoEntity?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default) =>
        await _context.MarcasVehiculos.AsNoTracking().FirstOrDefaultAsync(m => m.IdMarca == idMarca, cancellationToken);

    public async Task<MarcaVehiculoEntity?> ObtenerParaActualizarAsync(int idMarca, CancellationToken cancellationToken = default) =>
        await _context.MarcasVehiculos.FirstOrDefaultAsync(m => m.IdMarca == idMarca, cancellationToken);

    public async Task<List<MarcaVehiculoEntity>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default)
    {
        var q = _context.MarcasVehiculos.AsNoTracking();
        if (soloActivos)
            q = q.Where(m => m.EstadoMarca == CatalogoEstados.Activo);
        return await q.OrderBy(m => m.EstadoMarca).ThenBy(m => m.NombreMarca).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdMarca, CancellationToken cancellationToken = default)
    {
        var n = nombre.Trim();
        return await _context.MarcasVehiculos.AnyAsync(m =>
            (excludeIdMarca == null || m.IdMarca != excludeIdMarca) &&
            m.NombreMarca.ToLower() == n.ToLower(), cancellationToken);
    }

    public async Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdMarca, CancellationToken cancellationToken = default)
    {
        var c0 = codigo.Trim().ToUpperInvariant();
        return await _context.MarcasVehiculos.AnyAsync(m =>
            (excludeIdMarca == null || m.IdMarca != excludeIdMarca) &&
            m.CodigoMarca.ToUpper() == c0, cancellationToken);
    }

    public async Task<int> ContarVehiculosNoInactivosPorMarcaAsync(int idMarca, CancellationToken cancellationToken = default) =>
        await _context.Vehiculos.CountAsync(v =>
            v.IdMarca == idMarca &&
            v.EstadoVehiculo != VehiculoEstados.Inactivo, cancellationToken);

    public async Task InsertarAsync(MarcaVehiculoEntity entity, CancellationToken cancellationToken = default) =>
        await _context.MarcasVehiculos.AddAsync(entity, cancellationToken);
}
