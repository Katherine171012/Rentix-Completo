using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.Vehiculo;

namespace Rentix.Catalogo.Business.Interfaces;

public interface IVehiculoService
{
    Task<VehiculoResponse> CrearVehiculoAsync(CrearVehiculoRequest request, CancellationToken cancellationToken = default);
    Task<VehiculoResponse> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<IEnumerable<VehiculoResponse>> ListarVehiculosAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default);
    Task<BusinessPagedResult<VehiculoResponse>> BuscarVehiculosAsync(VehiculoFiltroRequest filtro, CancellationToken cancellationToken = default);
    Task<OperationResult> ActualizarVehiculoAsync(ActualizarVehiculoRequest request, bool forzarCambioLocalizacion, CancellationToken cancellationToken = default);
    Task<OperationResult> InactivarVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<OperationResult> ActivarVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default);
}
