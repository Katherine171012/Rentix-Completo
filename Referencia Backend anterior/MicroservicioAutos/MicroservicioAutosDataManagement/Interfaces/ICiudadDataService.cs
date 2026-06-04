using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface ICiudadDataService
    {
        Task<CiudadDataModel?> ObtenerPorIdAsync(int idCiudad, CancellationToken cancellationToken = default);

        Task<List<CiudadDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<List<CiudadDataModel>> ListarPorPaisAsync(int idPais, bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<DataPagedResult<CiudadDataModel>> BuscarPaginadoAsync(CiudadFiltroDataModel filtro, CancellationToken cancellationToken = default);

        Task<bool> ExisteNombreEnPaisNormalizadoAsync(int idPais, string nombreCiudad, int? excludeIdCiudad, CancellationToken cancellationToken = default);

        Task<int> ContarLocalizacionesCatalogoActivasPorCiudadAsync(int idCiudad, CancellationToken cancellationToken = default);

        Task<CiudadDataModel> CrearAsync(CiudadDataModel model, CancellationToken cancellationToken = default);

        Task ActualizarAsync(CiudadDataModel model, CancellationToken cancellationToken = default);

        Task InactivarAsync(int idCiudad, CancellationToken cancellationToken = default);
    }
}
