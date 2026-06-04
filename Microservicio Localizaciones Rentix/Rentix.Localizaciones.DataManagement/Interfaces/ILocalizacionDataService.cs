using Rentix.Localizaciones.DataManagement.Common;
using Rentix.Localizaciones.DataManagement.Models;

namespace Rentix.Localizaciones.DataManagement.Interfaces;

public interface ILocalizacionDataService
{
    Task<LocalizacionDataModel?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default);
    Task<List<LocalizacionDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
    Task<DataPagedResult<LocalizacionDataModel>> BuscarPaginadoAsync(LocalizacionFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<LocalizacionDataModel> CrearAsync(LocalizacionDataModel model, CancellationToken cancellationToken = default);
    Task ActualizarAsync(LocalizacionDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int idLocalizacion, CancellationToken cancellationToken = default);
}
