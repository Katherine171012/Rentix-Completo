using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;

namespace Rentix.Reservas.Business.Interfaces;

public interface IReservaExtraService
{
    Task<OperationResult> AgregarExtraAsync(AgregarReservaExtraRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> QuitarExtraAsync(int idReservaXExtra, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReservaExtraResponse>> ListarExtrasPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
}
