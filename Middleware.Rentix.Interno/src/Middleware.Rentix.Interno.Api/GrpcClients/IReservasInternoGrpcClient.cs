using Middleware.Rentix.Interno.Business.DTOs.Reservas;
using Middleware.Rentix.Interno.Business.Models.Common;
using Rentix.Grpc.ReservasInterno;

namespace Middleware.Rentix.Interno.Api.GrpcClients;

public interface IReservasInternoGrpcClient
{
    bool IsReady { get; }

    Task<(int StatusCode, ReservaResponse? Data, string Message, IReadOnlyList<string> Errors)> CrearAsync(
        ReservasInternoAuthContext auth,
        CrearReservaRequest request,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, ReservaResponse? Data, string Message, IReadOnlyList<string> Errors)> ObtenerPorIdAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> ActualizarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        ActualizarReservaRequest request,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, IReadOnlyList<ReservaResponse> Data, string Message, IReadOnlyList<string> Errors)> ListarAsync(
        ReservasInternoAuthContext auth,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, BusinessPagedResult<ReservaResponse>? Data, string Message, IReadOnlyList<string> Errors)> BuscarAsync(
        ReservasInternoAuthContext auth,
        ReservaFiltroRequest request,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, ConfirmarReservaOutcome? Data, string Message, IReadOnlyList<string> Errors)> ConfirmarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> CancelarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> ReprogramarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        ReprogramarReservaRequest request,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> IniciarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default);

    Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> FinalizarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default);
}
