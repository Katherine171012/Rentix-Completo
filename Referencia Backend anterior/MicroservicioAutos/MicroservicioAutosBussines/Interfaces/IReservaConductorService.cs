using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.ReservaConductor;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IReservaConductorService
    {
        Task<OperationResult> AsignarConductorAsync(AsignarReservaConductorRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> QuitarConductorAsync(int idReservaXConductor, CancellationToken cancellationToken = default);
        Task<IEnumerable<ReservaConductorResponse>> ListarConductoresPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
    }
}
