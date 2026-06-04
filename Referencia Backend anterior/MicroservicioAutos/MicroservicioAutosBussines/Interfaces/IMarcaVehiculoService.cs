using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.MarcaVehiculo;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IMarcaVehiculoService
    {
        Task<MarcaVehiculoResponse> CrearMarcaAsync(CrearMarcaVehiculoRequest request, CancellationToken cancellationToken = default);

        Task<OperationResult> ActualizarMarcaAsync(ActualizarMarcaVehiculoRequest request, CancellationToken cancellationToken = default);

        Task<MarcaVehiculoResponse?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default);

        Task<IEnumerable<MarcaVehiculoResponse>> ListarMarcasAsync(bool soloActivos = false, CancellationToken cancellationToken = default);

        Task<OperationResult> InactivarMarcaAsync(int idMarca, bool forzar, CancellationToken cancellationToken = default);
    }
}
