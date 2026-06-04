using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IAuditoriaDataService
    {
        Task<AuditoriaDataModel?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default);
        Task<List<AuditoriaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
        Task<List<AuditoriaDataModel>> ListarPorTablaAsync(string tablaAfectada, CancellationToken cancellationToken = default);
        Task<List<AuditoriaDataModel>> ListarPorUsuarioAsync(string usuarioEjecutor, CancellationToken cancellationToken = default);
        Task<DataPagedResult<AuditoriaDataModel>> BuscarPaginadoAsync(AuditoriaFiltroDataModel filtro, CancellationToken cancellationToken = default);
        Task RegistrarAsync(AuditoriaDataModel model, CancellationToken cancellationToken = default);
    }
}
