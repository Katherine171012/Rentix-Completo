using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Interfaces;

public interface IReservaExtraDataService
{
    Task<ReservaExtraDataModel?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ReservaExtraDataModel>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default);
    Task<bool> ExisteReservaExtraAsync(int idReserva, int idExtra, int? excludeId, CancellationToken cancellationToken = default);
    Task<ReservaExtraDataModel> CrearAsync(ReservaExtraDataModel model, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ReservaExtraDataModel model, CancellationToken cancellationToken = default);
    Task InactivarAsync(int id, string? motivo, CancellationToken cancellationToken = default);
    Task<decimal> SumarSubtotalExtrasPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
}
