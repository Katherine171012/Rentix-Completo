using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Ciudad;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface ICiudadService
    {
        Task<CiudadResponse> CrearCiudadAsync(CrearCiudadRequest request, CancellationToken cancellationToken = default);

        Task<OperationResult> ActualizarCiudadAsync(ActualizarCiudadRequest request, CancellationToken cancellationToken = default);

        Task<CiudadResponse?> ObtenerPorIdAsync(int idCiudad, CancellationToken cancellationToken = default);

        Task<IEnumerable<CiudadResponse>> ListarCiudadesAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<IEnumerable<CiudadResponse>> ListarCiudadesPorPaisAsync(int idPais, bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<BusinessPagedResult<CiudadResponse>> BuscarCiudadesAsync(CiudadFiltroRequest filtro, CancellationToken cancellationToken = default);

        Task<OperationResult> InactivarCiudadAsync(int idCiudad, bool forzar, CancellationToken cancellationToken = default);
    }
}
