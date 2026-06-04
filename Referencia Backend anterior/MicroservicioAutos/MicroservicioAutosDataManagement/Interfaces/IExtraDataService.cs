using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IExtraDataService
    {
        Task<ExtraDataModel?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default);

        Task<ExtraDataModel?> ObtenerPorCodigoAsync(string codigoExtra, CancellationToken cancellationToken = default);

        Task<List<ExtraDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdExtra, CancellationToken cancellationToken = default);

        Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdExtra, CancellationToken cancellationToken = default);

        Task<ExtraDataModel> CrearAsync(ExtraDataModel model, CancellationToken cancellationToken = default);

        Task ActualizarAsync(ExtraDataModel model, CancellationToken cancellationToken = default);

        Task EliminarLogicoAsync(int idExtra, CancellationToken cancellationToken = default);
    }
}
