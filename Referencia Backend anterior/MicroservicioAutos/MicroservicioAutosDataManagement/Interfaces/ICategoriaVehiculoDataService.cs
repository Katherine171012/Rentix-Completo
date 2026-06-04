using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface ICategoriaVehiculoDataService
    {
        Task<CategoriaVehiculoDataModel?> ObtenerPorIdAsync(int idCategoria, CancellationToken cancellationToken = default);

        Task<List<CategoriaVehiculoDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdCategoria, CancellationToken cancellationToken = default);

        Task<int> ContarVehiculosOperativosPorCategoriaAsync(int idCategoria, CancellationToken cancellationToken = default);

        Task<CategoriaVehiculoDataModel> CrearAsync(CategoriaVehiculoDataModel model, CancellationToken cancellationToken = default);

        Task ActualizarAsync(CategoriaVehiculoDataModel model, CancellationToken cancellationToken = default);

        Task InactivarAsync(int idCategoria, CancellationToken cancellationToken = default);
    }
}
