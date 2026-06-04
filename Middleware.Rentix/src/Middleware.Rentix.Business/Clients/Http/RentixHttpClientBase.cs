using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Exceptions;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Business.Clients.Http;

public abstract class RentixHttpClientBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly RentixServicesOptions _options;
    private readonly ILogger _logger;

    protected RentixHttpClientBase(
        IHttpClientFactory httpClientFactory,
        IOptions<RentixServicesOptions> options,
        ILogger logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected async Task<DownstreamResult<TData>> GetBookingAsync<TData>(
        string httpClientName,
        string relativePath,
        CancellationToken cancellationToken = default)
        where TData : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, NormalizeRelativePath(relativePath));
        ApplyInternalServiceHeaders(request);
        return await SendBookingAsync<TData>(httpClientName, request, cancellationToken);
    }

    protected async Task<DownstreamResult<TData>> PostBookingAsync<TBody, TData>(
        string httpClientName,
        string relativePath,
        TBody body,
        CancellationToken cancellationToken = default)
        where TData : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, NormalizeRelativePath(relativePath))
        {
            Content = JsonContent.Create(body, options: JsonOptions)
        };
        ApplyInternalServiceHeaders(request);
        return await SendBookingAsync<TData>(httpClientName, request, cancellationToken);
    }

    protected async Task<DownstreamResult<TData>> PostInternoAsync<TBody, TData>(
        string httpClientName,
        string relativePath,
        TBody body,
        CancellationToken cancellationToken = default)
        where TData : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, NormalizeRelativePath(relativePath))
        {
            Content = JsonContent.Create(body, options: JsonOptions)
        };
        ApplyInternalServiceHeaders(request);

        using var response = await SendAsyncWithLogging(httpClientName, request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new RentixIntegrationException(
                $"No se pudo resolver participante en MS.Clientes ({(int)response.StatusCode}).",
                (int)response.StatusCode);
        }

        var envelope = await response.Content.ReadFromJsonAsync<InternoApiResponse<TData>>(JsonOptions, cancellationToken);
        if (envelope?.Data is null)
            throw new RentixIntegrationException("Respuesta inválida del microservicio MS.Clientes.");

        return DownstreamResult<TData>.Ok((int)response.StatusCode, "Operación exitosa", envelope.Data);
    }

    private async Task<DownstreamResult<TData>> SendBookingAsync<TData>(
        string httpClientName,
        HttpRequestMessage request,
        CancellationToken cancellationToken)
        where TData : class
    {
        using var response = await SendAsyncWithLogging(httpClientName, request, cancellationToken);
        return await MapBookingResponseAsync<TData>(response, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendAsyncWithLogging(
        string httpClientName,
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient(httpClientName);
        var path = request.RequestUri?.ToString() ?? "(sin ruta)";
        var sw = Stopwatch.StartNew();

        _logger.LogInformation(
            "HTTP {Method} {Client} {Path} (timeout cliente={Timeout}s)",
            request.Method,
            httpClientName,
            path,
            client.Timeout.TotalSeconds);

        try
        {
            var response = await client.SendAsync(request, cancellationToken);
            sw.Stop();
            _logger.LogInformation(
                "HTTP {Method} {Client} {Path} -> {StatusCode} en {ElapsedMs}ms",
                request.Method,
                httpClientName,
                path,
                (int)response.StatusCode,
                sw.ElapsedMilliseconds);
            return response;
        }
        catch (Exception ex) when (ex is TaskCanceledException or OperationCanceledException)
        {
            sw.Stop();
            _logger.LogWarning(
                ex,
                "HTTP {Method} {Client} {Path} cancelado o timeout tras {ElapsedMs}ms (timeout cliente={Timeout}s)",
                request.Method,
                httpClientName,
                path,
                sw.ElapsedMilliseconds,
                client.Timeout.TotalSeconds);
            throw;
        }
    }

    private static async Task<DownstreamResult<TData>> MapBookingResponseAsync<TData>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
        where TData : class
    {
        var status = (int)response.StatusCode;

        if (response.IsSuccessStatusCode)
        {
            var envelope = await response.Content.ReadFromJsonAsync<BookingApiEnvelope<TData>>(JsonOptions, cancellationToken);
            if (envelope?.Data is null)
                return DownstreamResult<TData>.Fail(502, "Respuesta inválida del microservicio.");

            return DownstreamResult<TData>.Ok(
                envelope.Status > 0 ? envelope.Status : status,
                string.IsNullOrWhiteSpace(envelope.Mensaje) ? "Operación exitosa" : envelope.Mensaje,
                envelope.Data);
        }

        var error = await response.Content.ReadFromJsonAsync<BookingApiErrorResponse>(JsonOptions, cancellationToken);
        return DownstreamResult<TData>.Fail(
            error?.Status > 0 ? error.Status : status,
            error?.Mensaje ?? "Error al invocar microservicio Rentix.",
            error?.Errors);
    }

    private void ApplyInternalServiceHeaders(HttpRequestMessage request)
    {
        var key = _options.InternalServiceKey;
        if (string.IsNullOrWhiteSpace(key))
            return;

        request.Headers.TryAddWithoutValidation(InternalServiceAuthConstants.HeaderName, key);
    }

    private static string NormalizeRelativePath(string relativePath) =>
        relativePath.TrimStart('/');

    private sealed class InternoApiResponse<T>
    {
        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }
}
