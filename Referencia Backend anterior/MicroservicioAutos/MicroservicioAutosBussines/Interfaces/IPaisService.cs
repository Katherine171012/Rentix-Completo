using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Pais;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IPaisService
    {
        Task<PaisResponse> CrearPaisAsync(CrearPaisRequest request, CancellationToken cancellationToken = default);

        Task<OperationResult> ActualizarPaisAsync(ActualizarPaisRequest request, CancellationToken cancellationToken = default);

        Task<PaisResponse?> ObtenerPorIdAsync(int idPais, CancellationToken cancellationToken = default);

        Task<IEnumerable<PaisResponse>> ListarPaisesAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<OperationResult> InactivarPaisAsync(int idPais, bool forzar, CancellationToken cancellationToken = default);
    }
}
