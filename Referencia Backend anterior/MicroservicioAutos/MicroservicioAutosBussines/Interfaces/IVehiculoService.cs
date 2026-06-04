using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Vehiculo;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IVehiculoService
    {
        Task<VehiculoResponse> CrearVehiculoAsync(CrearVehiculoRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> ActualizarVehiculoAsync(ActualizarVehiculoRequest request, bool forzarCambioLocalizacion = false, CancellationToken cancellationToken = default);
        Task<VehiculoResponse?> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default);
        Task<IEnumerable<VehiculoResponse>> ListarVehiculosAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default);
        Task<BusinessPagedResult<VehiculoResponse>> BuscarVehiculosAsync(VehiculoFiltroRequest filtro, CancellationToken cancellationToken = default);
        Task<IEnumerable<VehiculoResponse>> BuscarVehiculosDisponiblesAsync(BuscarVehiculoDisponibleRequest request, CancellationToken cancellationToken = default);
        Task<bool> VerificarDisponibilidadAsync(VerificarDisponibilidadVehiculoRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> InactivarVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default);
        Task<OperationResult> ActivarVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default);
        Task<OperationResult> MarcarMantenimientoAsync(int idVehiculo, CancellationToken cancellationToken = default);
        Task<OperationResult> MarcarDisponibleAsync(int idVehiculo, CancellationToken cancellationToken = default);
    }
}
