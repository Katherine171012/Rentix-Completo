using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Conductor;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IConductorService
    {
        Task<ConductorResponse> CrearConductorAsync(CrearConductorRequest request, CancellationToken cancellationToken = default);

        Task<ConductorResponse> ActualizarConductorAsync(ActualizarConductorRequest request, CancellationToken cancellationToken = default);

        Task<ConductorResponse?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default);

        Task<IEnumerable<ConductorResponse>> ListarConductoresAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default);

        Task<BusinessPagedResult<ConductorResponse>> BuscarConductoresAsync(ConductorFiltroRequest filtro, CancellationToken cancellationToken = default);

        Task<OperationResult> InactivarConductorAsync(int idConductor, CancellationToken cancellationToken = default);
    }
}
