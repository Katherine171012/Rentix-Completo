using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IExtraRepository
    {
        Task<ExtraEntity?> ObtenerPorIdAsync(int idExtra);

        Task<ExtraEntity?> ObtenerPorCodigoAsync(string codigoExtra);

        Task<ExtraEntity?> ObtenerParaActualizarAsync(int idExtra);

        Task<List<ExtraEntity>> ListarAsync(bool soloActivos = false);

        Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdExtra);

        Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdExtra);

        Task InsertarAsync(ExtraEntity extra);

        Task EliminarAsync(int idExtra);

        Task<int> GuardarCambiosAsync();
    }
}
