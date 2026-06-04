using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IReservaConductorDataService
    {
        Task<ReservaConductorDataModel?> ObtenerPorIdAsync(int idReservaXConductor, CancellationToken cancellationToken = default);
        Task<List<ReservaConductorDataModel>> ListarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
        Task<ReservaConductorDataModel?> ObtenerConductorPrincipalAsync(int idReserva, CancellationToken cancellationToken = default);

        Task QuitarMarcaPrincipalEnReservaAsync(int idReserva, CancellationToken cancellationToken = default);

        Task<ReservaConductorDataModel> CrearAsync(ReservaConductorDataModel model, CancellationToken cancellationToken = default);
        Task EliminarAsync(int idReservaXConductor, CancellationToken cancellationToken = default);
        Task EliminarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
    }
}
