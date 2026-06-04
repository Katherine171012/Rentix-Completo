using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;

namespace Rentix.Reservas.Business.Interfaces;

public interface IReservaConductorService
{
    Task<OperationResult> AsignarConductorAsync(AsignarReservaConductorRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> QuitarConductorAsync(int idReservaXConductor, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReservaConductorResponse>> ListarConductoresPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
}
