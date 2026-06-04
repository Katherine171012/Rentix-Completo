using Rentix.Reservas.DataAccess.Entities;

namespace Rentix.Reservas.DataAccess.Repositories.Interfaces;

public interface IReservaRepository
{
    Task<ReservaEntity?> ObtenerPorIdAsync(int idReserva, CancellationToken cancellationToken = default);
    Task<ReservaEntity?> ObtenerParaActualizarAsync(int idReserva, CancellationToken cancellationToken = default);
    Task<List<ReservaEntity>> ListarAsync(bool soloActivas, CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoReservaAsync(string codigoReserva, int? excludeIdReserva, CancellationToken cancellationToken = default);
    Task<ReservaEntity?> ObtenerPorCodigoAsync(string codigoReserva, CancellationToken cancellationToken = default);
    Task<List<ReservaEntity>> ListarPorVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<bool> ExisteSolapeVehiculoAsync(
        int idVehiculo,
        DateTime fechaInicio,
        DateTime fechaFin,
        int? excluirIdReserva,
        CancellationToken cancellationToken = default);
    Task<int> ContarCodigosConPrefijoAsync(string prefijo, CancellationToken cancellationToken = default);
    Task InsertarAsync(ReservaEntity entity, CancellationToken cancellationToken = default);

    Task<(List<ReservaEntity> Items, long Total)> BuscarPaginadoAsync(
        int? idCliente,
        int? idVehiculo,
        string? estado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? creadoPorUsuario,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
