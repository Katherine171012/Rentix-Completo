using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Extra;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IExtraService
    {
        Task<ExtraResponse> CrearExtraAsync(CrearExtraRequest request, CancellationToken cancellationToken = default);

        Task<OperationResult> ActualizarExtraAsync(ActualizarExtraRequest request, CancellationToken cancellationToken = default);

        Task<ExtraResponse?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default);

        Task<IEnumerable<ExtraResponse>> ListarExtrasAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<OperationResult> InactivarExtraAsync(int idExtra, CancellationToken cancellationToken = default);
    }
}
