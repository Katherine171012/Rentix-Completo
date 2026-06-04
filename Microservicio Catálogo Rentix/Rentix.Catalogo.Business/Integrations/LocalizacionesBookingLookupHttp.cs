using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Rentix.Catalogo.Business.Models.Settings;

namespace Rentix.Catalogo.Business.Integrations;

public sealed class LocalizacionesBookingLookupHttp : ILocalizacionesBookingLookup
{
    public const string HttpClientName = "BookingLocalizacionesLookup";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly BookingIntegrationsOptions _options;
    private readonly string? _internalServiceKey;

    public LocalizacionesBookingLookupHttp(
        IHttpClientFactory httpClientFactory,
        IOptions<BookingIntegrationsOptions> options,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _internalServiceKey = configuration["InternalServiceKey"];
    }

    public async Task<LocalizacionBookingSnapshot?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default)
    {
        if (idLocalizacion <= 0 || string.IsNullOrWhiteSpace(_options.LocalizacionesBaseUrl))
            return null;

        var url = $"{_options.LocalizacionesBaseUrl.TrimEnd('/')}/api/v1.0/interno/localizaciones/{idLocalizacion}";
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (!string.IsNullOrWhiteSpace(_internalServiceKey))
            request.Headers.TryAddWithoutValidation("X-Internal-Service-Key", _internalServiceKey);

        var client = _httpClientFactory.CreateClient(HttpClientName);
        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;

        var payload = await response.Content.ReadFromJsonAsync<InternoApiResponse<InternoLocalizacionDto>>(cancellationToken);
        if (payload?.Data is null)
            return null;

        var dto = payload.Data;
        return new LocalizacionBookingSnapshot
        {
            IdLocalizacion = dto.IdLocalizacion,
            Codigo = dto.CodigoLocalizacion ?? string.Empty,
            Nombre = dto.NombreLocalizacion ?? string.Empty,
            Direccion = dto.DireccionLocalizacion ?? string.Empty
        };
    }

    private sealed class InternoApiResponse<T>
    {
        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }

    private sealed class InternoLocalizacionDto
    {
        [JsonPropertyName("idLocalizacion")]
        public int IdLocalizacion { get; set; }

        [JsonPropertyName("codigoLocalizacion")]
        public string? CodigoLocalizacion { get; set; }

        [JsonPropertyName("nombreLocalizacion")]
        public string? NombreLocalizacion { get; set; }

        [JsonPropertyName("direccionLocalizacion")]
        public string? DireccionLocalizacion { get; set; }
    }
}
