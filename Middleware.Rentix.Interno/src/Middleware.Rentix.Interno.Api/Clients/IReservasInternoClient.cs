using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Reservas;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Clients;

public interface IReservasInternoClient
{
    Task<ReservasInternoCallResult> ListarAsync(CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> CrearAsync(CrearReservaRequest request, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> ActualizarAsync(int id, ActualizarReservaRequest request, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> BuscarAsync(ReservaFiltroRequest request, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> ConsultaAsync(ReservaFiltroRequest request, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> ConfirmarAsync(int id, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> CancelarAsync(int id, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> ReprogramarAsync(int id, ReprogramarReservaRequest request, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> IniciarAsync(int id, CancellationToken cancellationToken = default);
    Task<ReservasInternoCallResult> FinalizarAsync(int id, CancellationToken cancellationToken = default);
}
