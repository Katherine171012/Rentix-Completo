using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IReservaExtraRepository
    {
        Task<ReservaExtraEntity?> ObtenerPorIdAsync(int idReservaXExtra);
        Task<List<ReservaExtraEntity>> ListarPorReservaAsync(int idReserva);
        Task InsertarAsync(ReservaExtraEntity reservaExtra);
        Task EliminarAsync(int idReservaXExtra);
        Task EliminarPorReservaAsync(int idReserva);
        Task<int> GuardarCambiosAsync();
    }
}
