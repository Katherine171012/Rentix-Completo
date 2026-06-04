using Rentix.Catalogo.DataAccess.Entities;

namespace Rentix.Catalogo.DataAccess.Repositories.Interfaces;

public interface IMarcaVehiculoRepository
{
    Task<MarcaVehiculoEntity?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default);
    Task<MarcaVehiculoEntity?> ObtenerParaActualizarAsync(int idMarca, CancellationToken cancellationToken = default);
    Task<List<MarcaVehiculoEntity>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default);
    Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdMarca, CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdMarca, CancellationToken cancellationToken = default);
    Task<int> ContarVehiculosNoInactivosPorMarcaAsync(int idMarca, CancellationToken cancellationToken = default);
    Task InsertarAsync(MarcaVehiculoEntity entity, CancellationToken cancellationToken = default);
}
