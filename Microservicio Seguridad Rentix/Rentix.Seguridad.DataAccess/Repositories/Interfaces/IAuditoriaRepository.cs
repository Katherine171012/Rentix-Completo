using Rentix.Seguridad.DataAccess.Entities;

namespace Rentix.Seguridad.DataAccess.Repositories.Interfaces;

public interface IAuditoriaRepository
{
    Task<AuditoriaEntity?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default);
    Task<List<AuditoriaEntity>> ListarAsync(CancellationToken cancellationToken = default);
}
