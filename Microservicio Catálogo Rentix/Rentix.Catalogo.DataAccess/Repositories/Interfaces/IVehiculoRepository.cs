using Rentix.Catalogo.DataAccess.Entities;

namespace Rentix.Catalogo.DataAccess.Repositories.Interfaces;

public interface IVehiculoRepository
{
    Task<VehiculoEntity?> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<VehiculoEntity?> ObtenerPorIdIgnorandoFiltroAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<VehiculoEntity?> ObtenerParaActualizarAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<List<VehiculoEntity>> ListarConRelacionesAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistePlacaCualquierEstadoAsync(string placaVehiculo, int? excludeIdVehiculo, CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoInternoCualquierEstadoAsync(string codigoInterno, int? excludeIdVehiculo, CancellationToken cancellationToken = default);
    Task InsertarAsync(VehiculoEntity entity, CancellationToken cancellationToken = default);
}
