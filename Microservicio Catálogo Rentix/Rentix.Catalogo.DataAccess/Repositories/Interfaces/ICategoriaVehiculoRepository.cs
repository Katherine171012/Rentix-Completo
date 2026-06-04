using Rentix.Catalogo.DataAccess.Entities;

namespace Rentix.Catalogo.DataAccess.Repositories.Interfaces;

public interface ICategoriaVehiculoRepository
{
    Task<CategoriaVehiculoEntity?> ObtenerPorIdAsync(int idCategoria, CancellationToken cancellationToken = default);
    Task<CategoriaVehiculoEntity?> ObtenerParaActualizarAsync(int idCategoria, CancellationToken cancellationToken = default);
    Task<List<CategoriaVehiculoEntity>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default);
    Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdCategoria, CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdCategoria, CancellationToken cancellationToken = default);
    Task<int> ContarVehiculosNoInactivosPorCategoriaAsync(int idCategoria, CancellationToken cancellationToken = default);
    Task InsertarAsync(CategoriaVehiculoEntity entity, CancellationToken cancellationToken = default);
}
