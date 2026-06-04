using Rentix.Reservas.DataAccess.Entities;

namespace Rentix.Reservas.DataAccess.Repositories.Interfaces;

public interface IReservaExtraRepository
{
    Task<ReservaExtraEntity?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ReservaExtraEntity?> ObtenerParaActualizarAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ReservaExtraEntity>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default);
    Task<bool> ExisteReservaExtraAsync(int idReserva, int idExtra, int? excludeId, CancellationToken cancellationToken = default);
    Task InsertarAsync(ReservaExtraEntity entity, CancellationToken cancellationToken = default);
}
