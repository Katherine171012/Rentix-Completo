using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IPaisDataService
    {
        Task<PaisDataModel?> ObtenerPorIdAsync(int idPais, CancellationToken cancellationToken = default);

        Task<List<PaisDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdPais, CancellationToken cancellationToken = default);

        Task<int> ContarCiudadesCatalogoActivasPorPaisAsync(int idPais, CancellationToken cancellationToken = default);

        Task<PaisDataModel> CrearAsync(PaisDataModel model, CancellationToken cancellationToken = default);

        Task ActualizarAsync(PaisDataModel model, CancellationToken cancellationToken = default);

        Task InactivarAsync(int idPais, CancellationToken cancellationToken = default);
    }
}
