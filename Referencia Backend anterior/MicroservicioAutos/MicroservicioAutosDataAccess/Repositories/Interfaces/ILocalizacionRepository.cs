using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface ILocalizacionRepository
    {
        Task<LocalizacionEntity?> ObtenerPorIdAsync(int idLocalizacion);
        Task<LocalizacionEntity?> ObtenerPorCodigoAsync(string codigoLocalizacion);
        Task<LocalizacionEntity?> ObtenerParaActualizarAsync(int idLocalizacion);
        Task<List<LocalizacionEntity>> ListarAsync(bool soloActivos = false);

        /// <summary>Incluye registros eliminados lógicamente (ignora filtro global) para unicidad de código.</summary>
        Task<bool> ExisteCodigoCualquierEstadoAsync(string codigoLocalizacion);

        Task InsertarAsync(LocalizacionEntity localizacion);
        Task EliminarAsync(int idLocalizacion);
        Task<int> GuardarCambiosAsync();
    }
}
