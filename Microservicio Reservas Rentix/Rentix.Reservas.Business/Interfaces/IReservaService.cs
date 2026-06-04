using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;

namespace Rentix.Reservas.Business.Interfaces;

public interface IReservaService
{
    Task<ReservaResponse> CrearReservaAsync(CrearReservaRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> ActualizarReservaAsync(ActualizarReservaRequest request, CancellationToken cancellationToken = default);
    Task<ReservaResponse?> ObtenerPorIdAsync(int idReserva, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReservaResponse>> ListarReservasAsync(string? usuarioFiltroVendedor, bool esAdministrador, CancellationToken cancellationToken = default);
    Task<BusinessPagedResult<ReservaResponse>> BuscarReservasAsync(ReservaFiltroRequest filtro, CancellationToken cancellationToken = default);
    Task<ConfirmarReservaOutcome> ConfirmarReservaAsync(int idReserva, string usuario, bool esAdministrador, bool esVendedor, CancellationToken cancellationToken = default);
    Task<OperationResult> CancelarReservaAsync(int idReserva, string usuario, bool esAdministrador, bool esVendedor, CancellationToken cancellationToken = default);
    Task<OperationResult> ReprogramarReservaAsync(int idReserva, ReprogramarReservaRequest request, string usuario, CancellationToken cancellationToken = default);
    Task<OperationResult> IniciarReservaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default);
    Task<OperationResult> FinalizarReservaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default);
}
