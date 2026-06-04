using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.ReservaExtra;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IReservaExtraService
    {
        Task<OperationResult> AgregarExtraAsync(AgregarReservaExtraRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> QuitarExtraAsync(int idReservaXExtra, CancellationToken cancellationToken = default);
        Task<IEnumerable<ReservaExtraResponse>> ListarExtrasPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
    }
}
