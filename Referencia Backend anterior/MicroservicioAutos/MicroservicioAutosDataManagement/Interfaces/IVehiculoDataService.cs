using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IVehiculoDataService
    {
        Task<VehiculoDataModel?> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default);
        Task<VehiculoDataModel?> ObtenerPorPlacaAsync(string placa, CancellationToken cancellationToken = default);
        Task<VehiculoDataModel?> ObtenerPorCodigoAsync(string codigoInterno, CancellationToken cancellationToken = default);

        Task<bool> ExistePlacaCualquierEstadoAsync(string placaVehiculo, int? excludeIdVehiculo, CancellationToken cancellationToken = default);

        Task<bool> ExisteCodigoInternoCualquierEstadoAsync(string codigoInterno, int? excludeIdVehiculo, CancellationToken cancellationToken = default);

        Task<List<VehiculoDataModel>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = false, CancellationToken cancellationToken = default);

        Task<DataPagedResult<VehiculoDataModel>> BuscarPaginadoAsync(VehiculoFiltroDataModel filtro, CancellationToken cancellationToken = default);
        Task<List<VehiculoDataModel>> BuscarDisponiblesAsync(int localizacionOrigen, DateTime fechaInicio, DateTime fechaFin, int? idCategoria = null, CancellationToken cancellationToken = default);
        Task<bool> VerificarDisponibilidadAsync(int idVehiculo, DateTime fechaInicio, DateTime fechaFin, int? excluirIdReserva = null, CancellationToken cancellationToken = default);
        Task<VehiculoDataModel> CrearAsync(VehiculoDataModel model, CancellationToken cancellationToken = default);
        Task ActualizarAsync(VehiculoDataModel model, CancellationToken cancellationToken = default);
        Task EliminarLogicoAsync(int idVehiculo, CancellationToken cancellationToken = default);
        Task ReactivarAsync(int idVehiculo, CancellationToken cancellationToken = default);
        Task CambiarEstadoAsync(int idVehiculo, string estado, CancellationToken cancellationToken = default);
    }
}
