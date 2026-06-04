using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Interfaces;

public interface IReservaConductorDataService
{
    Task<ReservaConductorDataModel?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ReservaConductorDataModel>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default);
    Task<bool> ExisteReservaConductorAsync(int idReserva, int idConductor, int? excludeId, CancellationToken cancellationToken = default);
    Task<ReservaConductorDataModel> CrearAsync(ReservaConductorDataModel model, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ReservaConductorDataModel model, CancellationToken cancellationToken = default);
    Task InactivarAsync(int id, string? motivo, CancellationToken cancellationToken = default);
    Task<ReservaConductorDataModel?> ObtenerPrincipalActivoPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
}
