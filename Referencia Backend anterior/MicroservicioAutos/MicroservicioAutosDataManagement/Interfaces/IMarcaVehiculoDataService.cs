using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IMarcaVehiculoDataService
    {
        Task<MarcaVehiculoDataModel?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default);

        Task<List<MarcaVehiculoDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdMarca, CancellationToken cancellationToken = default);

        Task<int> ContarVehiculosOperativosPorMarcaAsync(int idMarca, CancellationToken cancellationToken = default);

        Task<MarcaVehiculoDataModel> CrearAsync(MarcaVehiculoDataModel model, CancellationToken cancellationToken = default);

        Task ActualizarAsync(MarcaVehiculoDataModel model, CancellationToken cancellationToken = default);

        Task InactivarAsync(int idMarca, CancellationToken cancellationToken = default);
    }
}
