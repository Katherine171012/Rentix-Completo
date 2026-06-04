using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Interfaces;

public interface IMarcaVehiculoDataService
{
    Task<MarcaVehiculoDataModel?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default);
    Task<List<MarcaVehiculoDataModel>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default);
    Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdMarca, CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdMarca, CancellationToken cancellationToken = default);
    Task<int> ContarVehiculosNoInactivosPorMarcaAsync(int idMarca, CancellationToken cancellationToken = default);
    Task<MarcaVehiculoDataModel> CrearAsync(MarcaVehiculoDataModel model, CancellationToken cancellationToken = default);
    Task ActualizarAsync(MarcaVehiculoDataModel model, CancellationToken cancellationToken = default);
    Task InactivarAsync(int idMarca, CancellationToken cancellationToken = default);
}
