using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface ILocalizacionDataService
    {
        Task<LocalizacionDataModel?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default);
        Task<LocalizacionDataModel?> ObtenerPorCodigoAsync(string codigoLocalizacion, CancellationToken cancellationToken = default);
        Task<List<LocalizacionDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
        Task<DataPagedResult<LocalizacionDataModel>> BuscarPaginadoAsync(LocalizacionFiltroDataModel filtro, CancellationToken cancellationToken = default);
        Task<int> ContarVehiculosOperativosPorLocalizacionAsync(int idLocalizacion, CancellationToken cancellationToken = default);
        Task<LocalizacionDataModel> CrearAsync(LocalizacionDataModel model, CancellationToken cancellationToken = default);
        Task ActualizarAsync(LocalizacionDataModel model, CancellationToken cancellationToken = default);
        Task EliminarLogicoAsync(int idLocalizacion, CancellationToken cancellationToken = default);
    }
}
