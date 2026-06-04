using Rentix.Reservas.DataManagement.Common;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Interfaces;

public interface IFacturaDataService
{
    Task<FacturaDataModel?> ObtenerPorIdAsync(int idFactura, CancellationToken cancellationToken = default);
    Task<List<FacturaDataModel>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default);
    Task<List<FacturaDataModel>> ListarPorClienteAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<FacturaDataModel?> ObtenerPrimeraPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
    Task<DataPagedResult<FacturaDataModel>> BuscarPaginadoAsync(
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
    Task<bool> ExisteNumeroFacturaAsync(string numeroFactura, int? excludeIdFactura, CancellationToken cancellationToken = default);
    Task<FacturaDataModel> CrearAsync(FacturaDataModel model, CancellationToken cancellationToken = default);
    Task ActualizarAsync(FacturaDataModel model, CancellationToken cancellationToken = default);
    Task InactivarAsync(int idFactura, string? motivo, CancellationToken cancellationToken = default);
    Task AnularAsync(int idFactura, string usuario, CancellationToken cancellationToken = default);
}
