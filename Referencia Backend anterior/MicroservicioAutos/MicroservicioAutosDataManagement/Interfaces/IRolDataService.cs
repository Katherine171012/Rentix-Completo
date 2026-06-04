using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IRolDataService
    {
        Task<RolDataModel?> ObtenerPorIdAsync(int idRol, CancellationToken cancellationToken = default);
        Task<RolDataModel?> ObtenerPorNombreAsync(string nombreRol, CancellationToken cancellationToken = default);
        Task<List<RolDataModel>> ListarAsync(CancellationToken cancellationToken = default);
        Task<RolDataModel> CrearAsync(RolDataModel model, CancellationToken cancellationToken = default);
        Task ActualizarAsync(RolDataModel model, CancellationToken cancellationToken = default);
        Task EliminarLogicoAsync(int idRol, CancellationToken cancellationToken = default);
    }
}
