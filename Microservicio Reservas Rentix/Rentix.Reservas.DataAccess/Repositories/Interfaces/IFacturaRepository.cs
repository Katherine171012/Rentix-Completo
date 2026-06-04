using Rentix.Reservas.DataAccess.Entities;

namespace Rentix.Reservas.DataAccess.Repositories.Interfaces;

public interface IFacturaRepository
{
    Task<FacturaEntity?> ObtenerPorIdAsync(int idFactura, CancellationToken cancellationToken = default);
    Task<FacturaEntity?> ObtenerParaActualizarAsync(int idFactura, CancellationToken cancellationToken = default);
    Task<List<FacturaEntity>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default);
    Task<bool> ExisteNumeroFacturaAsync(string numeroFactura, int? excludeIdFactura, CancellationToken cancellationToken = default);
    Task InsertarAsync(FacturaEntity entity, CancellationToken cancellationToken = default);
    Task<List<FacturaEntity>> ListarPorClienteAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<FacturaEntity?> ObtenerPrimeraPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
    Task<(List<FacturaEntity> Items, long Total)> BuscarPaginadoAsync(
        int? idCliente,
        string? numero,
        string? estado,
        int? idReserva,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? creadoPorUsuario,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
