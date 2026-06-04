using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;

namespace Rentix.Reservas.Business.Interfaces;

public interface IFacturaService
{
    Task<FacturaResponse> GenerarFacturaAsync(GenerarFacturaRequest request, CancellationToken cancellationToken = default);
    Task<FacturaResponse?> ObtenerPorIdAsync(int idFactura, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default);
    Task<IEnumerable<FacturaResponse>> ListarFacturasAsync(string? usuario, bool esAdministrador, CancellationToken cancellationToken = default);
    Task<BusinessPagedResult<FacturaResponse>> BuscarFacturasAsync(FacturaFiltroRequest filtro, CancellationToken cancellationToken = default);
    Task<FacturaResponse?> ObtenerPorReservaAsync(int idReserva, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default);
    Task<IEnumerable<FacturaResponse>> ListarPorClienteAsync(int idCliente, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default);
    Task<string> GenerarTextoImpresionAsync(int idFactura, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default);
    Task<OperationResult> AnularFacturaAsync(int idFactura, string usuario, CancellationToken cancellationToken = default);
}
