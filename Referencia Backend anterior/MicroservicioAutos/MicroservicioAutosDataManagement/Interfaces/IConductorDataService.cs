using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IConductorDataService
    {
        Task<ConductorDataModel?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default);
        Task<ConductorDataModel?> ObtenerPorLicenciaAsync(string numeroLicencia, CancellationToken cancellationToken = default);
        Task<ConductorDataModel?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default);

        Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdConductor, CancellationToken cancellationToken = default);

        Task<bool> ExisteNumeroLicenciaCualquierEstadoAsync(string numeroLicencia, int? excludeIdConductor, CancellationToken cancellationToken = default);

        Task<List<ConductorDataModel>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = false, CancellationToken cancellationToken = default);
        Task<DataPagedResult<ConductorDataModel>> BuscarPaginadoAsync(ConductorFiltroDataModel filtro, CancellationToken cancellationToken = default);
        Task<ConductorDataModel> CrearAsync(ConductorDataModel model, CancellationToken cancellationToken = default);
        Task ActualizarAsync(ConductorDataModel model, CancellationToken cancellationToken = default);
        Task EliminarLogicoAsync(int idConductor, CancellationToken cancellationToken = default);
    }
}
