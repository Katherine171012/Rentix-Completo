using Rentix.Reservas.DataAccess.Entities;

namespace Rentix.Reservas.DataAccess.Repositories.Interfaces;

public interface IReservaConductorRepository
{
    Task<ReservaConductorEntity?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ReservaConductorEntity?> ObtenerParaActualizarAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ReservaConductorEntity>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default);
    Task<bool> ExisteReservaConductorAsync(int idReserva, int idConductor, int? excludeId, CancellationToken cancellationToken = default);
    Task InsertarAsync(ReservaConductorEntity entity, CancellationToken cancellationToken = default);
    Task<ReservaConductorEntity?> ObtenerPrincipalActivoPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
}
