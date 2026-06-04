using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IReservaExtraDataService
    {
        Task<ReservaExtraDataModel?> ObtenerPorIdAsync(int idReservaXExtra, CancellationToken cancellationToken = default);
        Task<List<ReservaExtraDataModel>> ListarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
        Task<ReservaExtraDataModel> CrearAsync(ReservaExtraDataModel model, CancellationToken cancellationToken = default);
        Task EliminarAsync(int idReservaXExtra, CancellationToken cancellationToken = default);
        Task EliminarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
    }
}
