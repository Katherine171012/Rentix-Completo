using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Auditoria;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IAuditoriaService
    {
        Task<AuditoriaResponse?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default);
        Task<IEnumerable<AuditoriaResponse>> ListarAuditoriasAsync(CancellationToken cancellationToken = default);
        Task<BusinessPagedResult<AuditoriaResponse>> BuscarAuditoriasAsync(AuditoriaFiltroRequest filtro, CancellationToken cancellationToken = default);
    }
}
