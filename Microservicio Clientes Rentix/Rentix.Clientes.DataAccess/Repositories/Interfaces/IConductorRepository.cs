using Rentix.Clientes.DataAccess.Entities;

namespace Rentix.Clientes.DataAccess.Repositories.Interfaces;

public interface IConductorRepository
{
    Task<ConductorEntity?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default);
    Task<ConductorEntity?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default);
    Task<ConductorEntity?> ObtenerPorLicenciaAsync(string numeroLicencia, CancellationToken cancellationToken = default);
    Task<ConductorEntity?> ObtenerParaActualizarAsync(int idConductor, CancellationToken cancellationToken = default);
    Task<List<ConductorEntity>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<ConductorEntity> Items, long Total)> BuscarPaginadoAsync(ConductorListFilter filtro, CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoCualquierEstadoAsync(string codigo, int? excludeIdConductor, CancellationToken cancellationToken = default);
    Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdConductor, CancellationToken cancellationToken = default);
    Task<bool> ExisteNumeroLicenciaCualquierEstadoAsync(string numeroLicencia, int? excludeIdConductor, CancellationToken cancellationToken = default);
    Task InsertarAsync(ConductorEntity entity, CancellationToken cancellationToken = default);
}
