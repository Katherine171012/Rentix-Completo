using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Auditoria;

namespace Rentix.Seguridad.Business.Interfaces;

public interface IAuditoriaService
{
    Task<AuditoriaResponse?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default);
    Task<IEnumerable<AuditoriaResponse>> ListarAuditoriasAsync(CancellationToken cancellationToken = default);
    Task<BusinessPagedResult<AuditoriaResponse>> BuscarAuditoriasAsync(AuditoriaFiltroRequest filtro, CancellationToken cancellationToken = default);
}
