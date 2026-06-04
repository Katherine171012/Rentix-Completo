using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IReservaDataService
    {
        Task<ReservaDataModel?> ObtenerPorIdAsync(int idReserva, CancellationToken cancellationToken = default);
        Task<ReservaDataModel?> ObtenerPorGuidAsync(Guid guid, CancellationToken cancellationToken = default);
        Task<List<ReservaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
        Task<List<ReservaDataModel>> ListarPorClienteAsync(int idCliente, CancellationToken cancellationToken = default);
        Task<List<ReservaDataModel>> ListarPorVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default);

        Task<bool> ExisteReservaConfirmadaVigenteOFuturaPorVehiculoAsync(int idVehiculo, DateTime desdeUtc, CancellationToken cancellationToken = default);

        Task<bool> ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorVehiculoAsync(int idVehiculo, DateTime desdeUtc, CancellationToken cancellationToken = default);

        Task<bool> ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorClienteAsync(int idCliente, DateTime desdeUtc, CancellationToken cancellationToken = default);

        Task<DataPagedResult<ReservaDataModel>> BuscarPaginadoAsync(ReservaFiltroDataModel filtro, CancellationToken cancellationToken = default);
        Task<ReservaDataModel> CrearAsync(ReservaDataModel model, CancellationToken cancellationToken = default);
        Task ActualizarAsync(ReservaDataModel model, CancellationToken cancellationToken = default);
        Task CambiarEstadoAsync(int idReserva, string estado, string usuario, CancellationToken cancellationToken = default);
        Task EliminarLogicoAsync(int idReserva, CancellationToken cancellationToken = default);

        /// <summary>CON + factura ACT en un solo SaveChanges.</summary>
        Task<FacturaDataModel> ConfirmarReservaEmitirFacturaAsync(
            int idReserva,
            string usuario,
            decimal impuestoPorcentaje,
            CancellationToken cancellationToken = default);

        /// <summary>CAN reserva y facturas operativas asociadas.</summary>
        Task CancelarReservaConFacturaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default);

        Task ActualizarMontosReservaAsync(
            int idReserva,
            decimal subtotal,
            decimal totalExtra,
            decimal total,
            string? usuario,
            CancellationToken cancellationToken = default);
    }
}
