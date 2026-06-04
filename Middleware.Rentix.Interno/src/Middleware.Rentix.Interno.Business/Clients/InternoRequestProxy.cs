using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Interno.Business.Settings;

namespace Middleware.Rentix.Interno.Business.Clients;

public sealed class InternoRequestProxy : IInternoRequestProxy
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly RentixInternoServicesOptions _options;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<InternoRequestProxy> _logger;

    public InternoRequestProxy(
        IHttpClientFactory httpClientFactory,
        IOptions<RentixInternoServicesOptions> options,
        IHttpContextAccessor httpContextAccessor,
        ILogger<InternoRequestProxy> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<InternoRawResult> ForwardAsync(
        string httpClientName,
        HttpMethod method,
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        var context = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("No hay HttpContext para reenviar la petición.");

        // Normalizar de api/v1/ a api/v1.0/ para compatibilidad absoluta con Azure
        if (relativePath.StartsWith("api/v1/", StringComparison.OrdinalIgnoreCase))
        {
            relativePath = "api/v1.0/" + relativePath.Substring(7);
        }
        else if (relativePath.StartsWith("/api/v1/", StringComparison.OrdinalIgnoreCase))
        {
            relativePath = "/api/v1.0/" + relativePath.Substring(8);
        }

        var path = InternoQueryPath.AppendQuery(relativePath, context.Request.QueryString.Value);
        using var request = new HttpRequestMessage(method, path.TrimStart('/'));
        ApplyHeaders(request, context);

        if (HasRequestBody(method))
        {
            var content = await CreateRequestContentAsync(context.Request, cancellationToken);
            if (content is not null)
                request.Content = content;
        }

        return await SendAsync(httpClientName, request, cancellationToken);
    }

    private async Task<InternoRawResult> SendAsync(
        string httpClientName,
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient(httpClientName);
        var path = request.RequestUri?.ToString() ?? "(sin ruta)";
        var sw = Stopwatch.StartNew();

        _logger.LogInformation("Proxy {Method} {Client} {Path}", request.Method, httpClientName, path);

        try
        {
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            sw.Stop();
            var body = response.Content is null
                ? null
                : await response.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogInformation(
                "Proxy {Method} {Client} -> {StatusCode} ({ElapsedMs}ms, {Bytes} bytes)",
                request.Method,
                httpClientName,
                (int)response.StatusCode,
                sw.ElapsedMilliseconds,
                body?.Length ?? 0);

            return new InternoRawResult
            {
                StatusCode = (int)response.StatusCode,
                ContentType = response.Content?.Headers.ContentType?.ToString(),
                Body = body
            };
        }
        catch (Exception ex) when (ex is TaskCanceledException or OperationCanceledException)
        {
            sw.Stop();
            _logger.LogWarning(ex, "Proxy {Method} {Client} timeout/cancelado", request.Method, httpClientName);
            throw;
        }
    }

    private static bool HasRequestBody(HttpMethod method) =>
        method != HttpMethod.Get && method != HttpMethod.Head && method != HttpMethod.Delete && method != HttpMethod.Trace;

    private static async Task<HttpContent?> CreateRequestContentAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        if (request.ContentLength is 0 && !request.Headers.ContainsKey("Transfer-Encoding"))
            return null;

        request.EnableBuffering();
        request.Body.Position = 0;

        var buffer = new MemoryStream();
        await request.Body.CopyToAsync(buffer, cancellationToken);
        if (buffer.Length == 0)
            return null;

        buffer.Position = 0;
        var content = new StreamContent(buffer);
        if (!string.IsNullOrWhiteSpace(request.ContentType))
            content.Headers.TryAddWithoutValidation("Content-Type", request.ContentType);

        request.Body.Position = 0;
        return content;
    }

    private void ApplyHeaders(HttpRequestMessage request, HttpContext context)
    {
        if (!string.IsNullOrWhiteSpace(_options.InternalServiceKey))
            request.Headers.TryAddWithoutValidation(InternalServiceAuthConstants.HeaderName, _options.InternalServiceKey);

        var auth = context.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrWhiteSpace(auth))
            request.Headers.TryAddWithoutValidation("Authorization", auth);

        if (context.Request.Headers.TryGetValue("Accept", out var accept))
            request.Headers.TryAddWithoutValidation("Accept", accept.ToString());
    }
}
