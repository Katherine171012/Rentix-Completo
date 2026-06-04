using Rentix.Localizaciones.DataAccess.Entities;

namespace Rentix.Localizaciones.DataAccess.Repositories.Interfaces;

public interface ILocalizacionRepository
{
    Task<LocalizacionEntity?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default);
    Task<LocalizacionEntity?> ObtenerPorCodigoAsync(string codigoLocalizacion, CancellationToken cancellationToken = default);
    Task<List<LocalizacionEntity>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
    Task<(List<LocalizacionEntity> Items, long Total)> BuscarPaginadoAsync(
        int? idCiudad,
        bool soloActivos,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoCualquierEstadoAsync(string codigoLocalizacion, CancellationToken cancellationToken = default);
    Task<LocalizacionEntity?> ObtenerParaActualizarAsync(int idLocalizacion, CancellationToken cancellationToken = default);
    Task InsertarAsync(LocalizacionEntity localizacion, CancellationToken cancellationToken = default);
    Task EliminarAsync(int idLocalizacion, CancellationToken cancellationToken = default);
}
