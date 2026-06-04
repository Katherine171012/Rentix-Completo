using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IReservaConductorRepository
    {
        Task<ReservaConductorEntity?> ObtenerPorIdAsync(int idReservaXConductor);
        Task<List<ReservaConductorEntity>> ListarPorReservaAsync(int idReserva);
        Task<ReservaConductorEntity?> ObtenerConductorPrincipalAsync(int idReserva);

        Task QuitarMarcaPrincipalEnReservaAsync(int idReserva);

        Task InsertarAsync(ReservaConductorEntity reservaConductor);
        Task EliminarAsync(int idReservaXConductor);
        Task EliminarPorReservaAsync(int idReserva);
        Task<int> GuardarCambiosAsync();
    }
}
