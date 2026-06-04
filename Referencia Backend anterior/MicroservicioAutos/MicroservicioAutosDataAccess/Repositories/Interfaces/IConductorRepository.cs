using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IConductorRepository
    {
        Task<ConductorEntity?> ObtenerPorIdAsync(int idConductor);
        Task<ConductorEntity?> ObtenerPorLicenciaAsync(string numeroLicencia);
        Task<ConductorEntity?> ObtenerPorIdentificacionAsync(string numeroIdentificacion);
        Task<ConductorEntity?> ObtenerParaActualizarAsync(int idConductor);
        Task<List<ConductorEntity>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = false);

        Task<bool> ExisteCodigoConductorCualquierEstadoAsync(string codigoConductor);

        Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdConductor);

        Task<bool> ExisteNumeroLicenciaCualquierEstadoAsync(string numeroLicencia, int? excludeIdConductor);

        Task InsertarAsync(ConductorEntity conductor);
        Task EliminarAsync(int idConductor);
        Task<int> GuardarCambiosAsync();
    }
}
