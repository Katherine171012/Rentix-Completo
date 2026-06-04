using Rentix.Catalogo.DataManagement.Common;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Interfaces;

public interface IVehiculoDataService
{
    Task<VehiculoDataModel?> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<VehiculoDataModel?> ObtenerPorIdIgnorandoFiltroAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<List<VehiculoDataModel>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default);
    Task<DataPagedResult<VehiculoDataModel>> BuscarPaginadoAsync(VehiculoFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<bool> ExistePlacaCualquierEstadoAsync(string placaVehiculo, int? excludeIdVehiculo, CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoInternoCualquierEstadoAsync(string codigoInterno, int? excludeIdVehiculo, CancellationToken cancellationToken = default);
    Task<VehiculoDataModel> CrearAsync(VehiculoDataModel model, CancellationToken cancellationToken = default);
    Task ActualizarAsync(VehiculoDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task ReactivarAsync(int idVehiculo, CancellationToken cancellationToken = default);
}
