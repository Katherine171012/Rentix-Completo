using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IVehiculoRepository
    {
        Task<VehiculoEntity?> ObtenerPorIdAsync(int idVehiculo);
        Task<VehiculoEntity?> ObtenerPorPlacaAsync(string placa);
        Task<VehiculoEntity?> ObtenerPorCodigoAsync(string codigoInterno);
        Task<VehiculoEntity?> ObtenerParaActualizarAsync(int idVehiculo);
        Task<List<VehiculoEntity>> ListarAsync();

        /// <summary>Cuenta vehículos no eliminados y no inactivos en la localización (para restricción al inactivar sede).</summary>
        Task<int> ContarOperativosPorLocalizacionAsync(int idLocalizacion);

        /// <summary>Incluye filas con borrado lógico (índice único en BD).</summary>
        Task<bool> ExistePlacaCualquierEstadoAsync(string placaVehiculo, int? excludeIdVehiculo);

        /// <summary>Incluye filas con borrado lógico (índice único en BD).</summary>
        Task<bool> ExisteCodigoInternoCualquierEstadoAsync(string codigoInterno, int? excludeIdVehiculo);

        Task InsertarAsync(VehiculoEntity vehiculo);
        Task EliminarAsync(int idVehiculo);
        Task ReactivarAsync(int idVehiculo);
        Task CambiarEstadoAsync(int idVehiculo, string estado);
        Task<int> GuardarCambiosAsync();
    }
}
