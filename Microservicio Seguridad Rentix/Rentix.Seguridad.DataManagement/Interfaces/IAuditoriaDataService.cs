using Rentix.Seguridad.DataManagement.Common;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Interfaces;

public interface IAuditoriaDataService
{
    Task<AuditoriaDataModel?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default);
    Task<List<AuditoriaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DataPagedResult<AuditoriaDataModel>> BuscarPaginadoAsync(AuditoriaFiltroDataModel filtro, CancellationToken cancellationToken = default);
}
