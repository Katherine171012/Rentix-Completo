using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IAuditoriaRepository
    {
        Task<AuditoriaEntity?> ObtenerPorIdAsync(long idAuditoria);
        Task<List<AuditoriaEntity>> ListarAsync();
        Task<List<AuditoriaEntity>> ListarPorTablaAsync(string tablaAfectada);
        Task<List<AuditoriaEntity>> ListarPorUsuarioAsync(string usuarioEjecutor);
        Task InsertarAsync(AuditoriaEntity auditoria);
        Task<int> GuardarCambiosAsync();
    }
}
