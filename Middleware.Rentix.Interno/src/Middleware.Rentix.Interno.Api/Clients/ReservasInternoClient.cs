using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Interno.Api.Grpc;
using Middleware.Rentix.Interno.Api.GrpcClients;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Reservas;
using Middleware.Rentix.Interno.Business.Models.Common;
using Middleware.Rentix.Interno.Business.Settings;
using ReservasInternoAuthContext = Rentix.Grpc.ReservasInterno.ReservasInternoAuthContext;

namespace Middleware.Rentix.Interno.Api.Clients;

public sealed class ReservasInternoClient : IReservasInternoClient
{
    private readonly IReservasInternoGrpcClient _grpcClient;
    private readonly IInternoRequestProxy _proxy;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly RentixInternoGrpcOptions _grpcOptions;
    private readonly ILogger<ReservasInternoClient> _logger;

    public ReservasInternoClient(
        IReservasInternoGrpcClient grpcClient,
        IInternoRequestProxy proxy,
        IHttpContextAccessor httpContextAccessor,
        IOptions<RentixInternoGrpcOptions> grpcOptions,
        ILogger<ReservasInternoClient> logger)
    {
        _grpcClient = grpcClient;
        _proxy = proxy;
        _httpContextAccessor = httpContextAccessor;
        _grpcOptions = grpcOptions.Value;
        _logger = logger;
    }

    public Task<ReservasInternoCallResult> ListarAsync(CancellationToken cancellationToken = default) =>
        ExecuteAsync(
            auth => _grpcClient.ListarAsync(auth, cancellationToken),
            (status, data, message, errors) => ReservasInternoCallResult.Ok(
                status,
                ApiResponse<IEnumerable<ReservaResponse>>.SuccessResponse(data)),
            RentixInternoApiPaths.Reservas.Base,
            HttpMethod.Get,
            cancellationToken);

    public Task<ReservasInternoCallResult> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(
            auth => _grpcClient.ObtenerPorIdAsync(auth, id, cancellationToken),
            (status, data, message, errors) => data is null
                ? ReservasInternoCallResult.Ok(status, new ApiErrorResponse(message, errors))
                : ReservasInternoCallResult.Ok(status, ApiResponse<ReservaResponse?>.SuccessResponse(data)),
            $"{RentixInternoApiPaths.Reservas.Base}/{id}",
            HttpMethod.Get,
            cancellationToken);

    public Task<ReservasInternoCallResult> CrearAsync(CrearReservaRequest request, CancellationToken cancellationToken = default) =>
        ExecuteAsync(
            auth => _grpcClient.CrearAsync(auth, request, cancellationToken),
            (status, data, message, errors) => data is null
                ? ReservasInternoCallResult.Ok(status, new ApiErrorResponse(message, errors))
                : ReservasInternoCallResult.Ok(status, ApiResponse<ReservaResponse>.SuccessResponse(data, message)),
            RentixInternoApiPaths.Reservas.Base,
            HttpMethod.Post,
            cancellationToken);

    public Task<ReservasInternoCallResult> ActualizarAsync(int id, ActualizarReservaRequest request, CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            auth => _grpcClient.ActualizarAsync(auth, id, request, cancellationToken),
            $"{RentixInternoApiPaths.Reservas.Base}/{id}",
            HttpMethod.Put,
            cancellationToken);

    public Task<ReservasInternoCallResult> BuscarAsync(ReservaFiltroRequest request, CancellationToken cancellationToken = default) =>
        ExecutePagedAsync(
            auth => _grpcClient.BuscarAsync(auth, request, cancellationToken),
            $"{RentixInternoApiPaths.Reservas.Base}/buscar",
            HttpMethod.Post,
            cancellationToken);

    public Task<ReservasInternoCallResult> ConsultaAsync(ReservaFiltroRequest request, CancellationToken cancellationToken = default) =>
        ExecutePagedAsync(
            auth => _grpcClient.BuscarAsync(auth, request, cancellationToken),
            $"{RentixInternoApiPaths.Reservas.Base}/consulta",
            HttpMethod.Get,
            cancellationToken);

    public Task<ReservasInternoCallResult> ConfirmarAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteConfirmarAsync(
            auth => _grpcClient.ConfirmarAsync(auth, id, cancellationToken),
            $"{RentixInternoApiPaths.Reservas.Base}/{id}/confirmar",
            cancellationToken);

    public Task<ReservasInternoCallResult> CancelarAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            auth => _grpcClient.CancelarAsync(auth, id, cancellationToken),
            $"{RentixInternoApiPaths.Reservas.Base}/{id}/cancelar",
            HttpMethod.Post,
            cancellationToken);

    public Task<ReservasInternoCallResult> ReprogramarAsync(int id, ReprogramarReservaRequest request, CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            auth => _grpcClient.ReprogramarAsync(auth, id, request, cancellationToken),
            $"{RentixInternoApiPaths.Reservas.Base}/{id}/reprogramar",
            HttpMethod.Post,
            cancellationToken);

    public Task<ReservasInternoCallResult> IniciarAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            auth => _grpcClient.IniciarAsync(auth, id, cancellationToken),
            $"{RentixInternoApiPaths.Reservas.Base}/{id}/iniciar",
            HttpMethod.Post,
            cancellationToken);

    public Task<ReservasInternoCallResult> FinalizarAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            auth => _grpcClient.FinalizarAsync(auth, id, cancellationToken),
            $"{RentixInternoApiPaths.Reservas.Base}/{id}/finalizar",
            HttpMethod.Post,
            cancellationToken);

    private async Task<ReservasInternoCallResult> ExecuteAsync(
        Func<ReservasInternoAuthContext, Task<(int StatusCode, IReadOnlyList<ReservaResponse> Data, string Message, IReadOnlyList<string> Errors)>> grpcCall,
        Func<int, IReadOnlyList<ReservaResponse>, string, IReadOnlyList<string>, ReservasInternoCallResult> mapSuccess,
        string restPath,
        HttpMethod restMethod,
        CancellationToken cancellationToken)
    {
        if (!ShouldUseGrpc())
            return await ProxyAsync(restPath, restMethod, cancellationToken);

        try
        {
            var auth = ReservasInternoAuthContextFactory.FromHttpContext(_httpContextAccessor.HttpContext);
            var (status, data, message, errors) = await grpcCall(auth);
            if (status is >= 200 and < 300)
                return mapSuccess(status, data, message, errors);

            return ReservasInternoCallResult.Ok(status, new ApiErrorResponse(message, errors));
        }
        catch (Exception ex) when (_grpcOptions.FallbackToRest)
        {
            _logger.LogWarning(ex, "gRPC Interno falló en {Path}; usando REST.", restPath);
            return await ProxyAsync(restPath, restMethod, cancellationToken);
        }
    }

    private async Task<ReservasInternoCallResult> ExecuteAsync(
        Func<ReservasInternoAuthContext, Task<(int StatusCode, ReservaResponse? Data, string Message, IReadOnlyList<string> Errors)>> grpcCall,
        Func<int, ReservaResponse?, string, IReadOnlyList<string>, ReservasInternoCallResult> mapSuccess,
        string restPath,
        HttpMethod restMethod,
        CancellationToken cancellationToken)
    {
        if (!ShouldUseGrpc())
            return await ProxyAsync(restPath, restMethod, cancellationToken);

        try
        {
            var auth = ReservasInternoAuthContextFactory.FromHttpContext(_httpContextAccessor.HttpContext);
            var (status, data, message, errors) = await grpcCall(auth);
            if (status is >= 200 and < 300)
                return mapSuccess(status, data, message, errors);

            return ReservasInternoCallResult.Ok(status, new ApiErrorResponse(message, errors));
        }
        catch (Exception ex) when (_grpcOptions.FallbackToRest)
        {
            _logger.LogWarning(ex, "gRPC Interno falló en {Path}; usando REST.", restPath);
            return await ProxyAsync(restPath, restMethod, cancellationToken);
        }
    }

    private async Task<ReservasInternoCallResult> ExecutePagedAsync(
        Func<ReservasInternoAuthContext, Task<(int StatusCode, BusinessPagedResult<ReservaResponse>? Data, string Message, IReadOnlyList<string> Errors)>> grpcCall,
        string restPath,
        HttpMethod restMethod,
        CancellationToken cancellationToken)
    {
        if (!ShouldUseGrpc())
            return await ProxyAsync(restPath, restMethod, cancellationToken);

        try
        {
            var auth = ReservasInternoAuthContextFactory.FromHttpContext(_httpContextAccessor.HttpContext);
            var (status, data, message, errors) = await grpcCall(auth);
            if (status is >= 200 and < 300 && data is not null)
                return ReservasInternoCallResult.Ok(status, ApiResponse<BusinessPagedResult<ReservaResponse>>.SuccessResponse(data));

            return ReservasInternoCallResult.Ok(status, new ApiErrorResponse(message, errors));
        }
        catch (Exception ex) when (_grpcOptions.FallbackToRest)
        {
            _logger.LogWarning(ex, "gRPC Interno falló en {Path}; usando REST.", restPath);
            return await ProxyAsync(restPath, restMethod, cancellationToken);
        }
    }

    private async Task<ReservasInternoCallResult> ExecuteOperationAsync(
        Func<ReservasInternoAuthContext, Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)>> grpcCall,
        string restPath,
        HttpMethod restMethod,
        CancellationToken cancellationToken)
    {
        if (!ShouldUseGrpc())
            return await ProxyAsync(restPath, restMethod, cancellationToken);

        try
        {
            var auth = ReservasInternoAuthContextFactory.FromHttpContext(_httpContextAccessor.HttpContext);
            var (status, data, message, errors) = await grpcCall(auth);
            if (status is >= 200 and < 300 && data is not null)
                return ReservasInternoCallResult.Ok(status, ApiResponse<OperationResult>.SuccessResponse(data, data.Message));

            return ReservasInternoCallResult.Ok(status, new ApiErrorResponse(message, errors));
        }
        catch (Exception ex) when (_grpcOptions.FallbackToRest)
        {
            _logger.LogWarning(ex, "gRPC Interno falló en {Path}; usando REST.", restPath);
            return await ProxyAsync(restPath, restMethod, cancellationToken);
        }
    }

    private async Task<ReservasInternoCallResult> ExecuteConfirmarAsync(
        Func<ReservasInternoAuthContext, Task<(int StatusCode, ConfirmarReservaOutcome? Data, string Message, IReadOnlyList<string> Errors)>> grpcCall,
        string restPath,
        CancellationToken cancellationToken)
    {
        if (!ShouldUseGrpc())
            return await ProxyAsync(restPath, HttpMethod.Post, cancellationToken);

        try
        {
            var auth = ReservasInternoAuthContextFactory.FromHttpContext(_httpContextAccessor.HttpContext);
            var (status, data, message, errors) = await grpcCall(auth);
            if (status is >= 200 and < 300 && data is not null)
                return ReservasInternoCallResult.Ok(status, ApiResponse<ConfirmarReservaOutcome>.SuccessResponse(data, data.Mensaje));

            return ReservasInternoCallResult.Ok(status, new ApiErrorResponse(message, errors));
        }
        catch (Exception ex) when (_grpcOptions.FallbackToRest)
        {
            _logger.LogWarning(ex, "gRPC Interno falló en {Path}; usando REST.", restPath);
            return await ProxyAsync(restPath, HttpMethod.Post, cancellationToken);
        }
    }

    private bool ShouldUseGrpc() => _grpcOptions.Enabled && _grpcClient.IsReady;

    private async Task<ReservasInternoCallResult> ProxyAsync(
        string relativePath,
        HttpMethod method,
        CancellationToken cancellationToken)
    {
        var raw = await _proxy.ForwardAsync(
            RentixHttpClientNames.Reservas,
            method,
            relativePath,
            cancellationToken);
        return ReservasInternoCallResult.FromProxy(raw);
    }

}
