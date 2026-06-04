using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IReservaRepository
    {
        Task<ReservaEntity?> ObtenerPorIdAsync(int idReserva);
        Task<ReservaEntity?> ObtenerPorGuidAsync(Guid guid);
        Task<ReservaEntity?> ObtenerParaActualizarAsync(int idReserva);
        Task<List<ReservaEntity>> ListarAsync();
        Task<List<ReservaEntity>> ListarPorClienteAsync(int idCliente);
        Task<List<ReservaEntity>> ListarPorVehiculoAsync(int idVehiculo);

        /// <summary>Reserva confirmada (CON/CFM) cuya vigencia aún no ha terminado respecto a <paramref name="desdeUtc"/>.</summary>
        Task<bool> ExisteReservaConfirmadaVigenteOFuturaPorVehiculoAsync(int idVehiculo, DateTime desdeUtc);

        /// <summary>Reserva PEN/CON que bloquea calendario y sigue vigente respecto a <paramref name="desdeUtc"/>.</summary>
        Task<bool> ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorVehiculoAsync(int idVehiculo, DateTime desdeUtc);

        Task<bool> ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorClienteAsync(int idCliente, DateTime desdeUtc);

        /// <summary>Otra reserva distinta que aún bloquea el calendario del vehículo (PEN/CON vigente).</summary>
        Task<bool> ExisteOtraReservaBloqueanteAsync(int idVehiculo, int excluirIdReserva);

        Task InsertarAsync(ReservaEntity reserva);
        Task EliminarAsync(int idReserva);
        Task<int> GuardarCambiosAsync();
    }
}
