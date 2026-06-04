using Rentix.Reservas.DataManagement.Common;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Interfaces;

public interface IReservaDataService
{
    Task<ReservaDataModel?> ObtenerPorIdAsync(int idReserva, CancellationToken cancellationToken = default);
    Task<ReservaDataModel?> ObtenerPorCodigoAsync(string codigoReserva, CancellationToken cancellationToken = default);
    Task<bool> VerificarDisponibilidadVehiculoAsync(
        int idVehiculo,
        DateTime fechaInicio,
        DateTime fechaFin,
        int? excluirIdReserva,
        CancellationToken cancellationToken = default);
    Task<string> GenerarCodigoReservaBookingAsync(CancellationToken cancellationToken = default);
    Task<List<ReservaDataModel>> ListarAsync(bool soloActivas, CancellationToken cancellationToken = default);
    Task<DataPagedResult<ReservaDataModel>> BuscarPaginadoAsync(
        int? idCliente,
        int? idVehiculo,
        string? estado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? creadoPorUsuario,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoReservaAsync(string codigoReserva, int? excludeIdReserva, CancellationToken cancellationToken = default);
    Task<bool> ExistePorIdAsync(int idReserva, CancellationToken cancellationToken = default);
    Task<ReservaDataModel> CrearAsync(ReservaDataModel model, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ReservaDataModel model, CancellationToken cancellationToken = default);
    Task InactivarAsync(int idReserva, string? motivo, CancellationToken cancellationToken = default);
    Task MarcarConfirmadaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default);
    Task MarcarCanceladaAsync(int idReserva, string usuario, string? motivo, CancellationToken cancellationToken = default);
    Task MarcarEmitidaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default);
    Task MarcarFinalizadaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default);
    Task ReprogramarFechasAsync(int idReserva, DateTime fechaInicio, DateTime fechaFin, string? observacion, string usuario, CancellationToken cancellationToken = default);
}
