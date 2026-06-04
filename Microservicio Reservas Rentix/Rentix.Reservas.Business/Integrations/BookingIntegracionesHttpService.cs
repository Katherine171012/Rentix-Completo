using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Models.Settings;

namespace Rentix.Reservas.Business.Integrations;

public sealed class BookingIntegracionesHttpService : IBookingIntegracionesService
{
    public const string HttpClientName = "BookingIntegrations";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly BookingIntegrationsOptions _options;
    private readonly string? _internalServiceKey;

    public BookingIntegracionesHttpService(
        IHttpClientFactory httpClientFactory,
        IOptions<BookingIntegrationsOptions> options,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _internalServiceKey = configuration["InternalServiceKey"];
    }

    public Task<int> ObtenerOCrearClienteAsync(BookingClienteUpsertDto cliente, CancellationToken cancellationToken = default) =>
        PostUpsertAsync(
            _options.ClientesBaseUrl,
            "api/v1.0/interno/clientes/obtener-o-crear",
            cliente,
            r => r.Data?.IdCliente,
            "Clientes",
            cancellationToken);

    public Task<int> ObtenerOCrearConductorAsync(BookingConductorUpsertDto conductor, CancellationToken cancellationToken = default) =>
        PostUpsertAsync(
            _options.ClientesBaseUrl,
            "api/v1.0/interno/conductores/obtener-o-crear",
            new
            {
                conductor.Nombres,
                conductor.Apellidos,
                conductor.TipoIdentificacion,
                conductor.NumeroIdentificacion,
                conductor.Correo,
                conductor.Telefono,
                conductor.FechaVencimientoLicencia,
                conductor.EdadConductor
            },
            r => r.Data?.IdConductor,
            "Clientes",
            cancellationToken);

    public Task<BookingVehiculoIntegracionDto?> ObtenerVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default) =>
        GetAsync<BookingVehiculoIntegracionDto, IntegracionVehiculoDto>(
            _options.CatalogoBaseUrl,
            $"api/v1.0/interno/vehiculos/{idVehiculo}",
            MapVehiculo,
            cancellationToken);

    public Task<BookingExtraIntegracionDto?> ObtenerExtraAsync(int idExtra, CancellationToken cancellationToken = default) =>
        GetAsync<BookingExtraIntegracionDto, IntegracionExtraDto>(
            _options.CatalogoBaseUrl,
            $"api/v1.0/interno/extras/{idExtra}",
            MapExtra,
            cancellationToken);

    public Task<BookingLocalizacionIntegracionDto?> ObtenerLocalizacionAsync(int idLocalizacion, CancellationToken cancellationToken = default) =>
        GetAsync<BookingLocalizacionIntegracionDto, IntegracionLocalizacionDto>(
            _options.LocalizacionesBaseUrl,
            $"api/v1.0/interno/localizaciones/{idLocalizacion}",
            MapLocalizacion,
            cancellationToken);

    public Task<BookingClienteIntegracionDto?> ObtenerClienteAsync(int idCliente, CancellationToken cancellationToken = default) =>
        GetAsync<BookingClienteIntegracionDto, IntegracionClienteDto>(
            _options.ClientesBaseUrl,
            $"api/v1.0/interno/clientes/{idCliente}",
            MapCliente,
            cancellationToken);

    public Task<BookingConductorIntegracionDto?> ObtenerConductorAsync(int idConductor, CancellationToken cancellationToken = default) =>
        GetAsync<BookingConductorIntegracionDto, IntegracionConductorDto>(
            _options.ClientesBaseUrl,
            $"api/v1.0/interno/conductores/{idConductor}",
            MapConductor,
            cancellationToken);

    private async Task<int> PostUpsertAsync<TBody>(
        string baseUrl,
        string relativePath,
        TBody body,
        Func<IntegracionApiResponse<IntegracionIdResponse>, int?> selector,
        string servicio,
        CancellationToken cancellationToken)
    {
        EnsureBaseUrl(baseUrl, servicio);
        using var request = new HttpRequestMessage(HttpMethod.Post, Combine(baseUrl, relativePath))
        {
            Content = JsonContent.Create(body)
        };
        ApplyInternalServiceHeaders(request);
        var client = _httpClientFactory.CreateClient(HttpClientName);
        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new BusinessException($"No se pudo resolver participante en {servicio} ({(int)response.StatusCode}).");

        var payload = await response.Content.ReadFromJsonAsync<IntegracionApiResponse<IntegracionIdResponse>>(cancellationToken);
        var id = selector(payload!);
        if (id is null or <= 0)
            throw new BusinessException($"Respuesta inválida del microservicio {servicio}.");
        return id.Value;
    }

    private async Task<TIntegracion?> GetAsync<TIntegracion, TData>(
        string baseUrl,
        string relativePath,
        Func<TData, TIntegracion?> mapper,
        CancellationToken cancellationToken)
        where TIntegracion : class
        where TData : class
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            return null;

        using var request = new HttpRequestMessage(HttpMethod.Get, Combine(baseUrl, relativePath));
        ApplyInternalServiceHeaders(request);
        var client = _httpClientFactory.CreateClient(HttpClientName);
        using var response = await client.SendAsync(request, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        if (!response.IsSuccessStatusCode)
            return null;

        var payload = await response.Content.ReadFromJsonAsync<IntegracionApiResponse<TData>>(cancellationToken);
        if (payload?.Data is null)
            return null;
        return mapper(payload.Data);
    }

    private static void EnsureBaseUrl(string baseUrl, string servicio)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new BusinessException($"Configure BookingIntegrations:{servicio}BaseUrl para completar la operación Booking.");
    }

    private void ApplyInternalServiceHeaders(HttpRequestMessage request)
    {
        if (string.IsNullOrWhiteSpace(_internalServiceKey))
            return;

        request.Headers.TryAddWithoutValidation("X-Internal-Service-Key", _internalServiceKey);
    }

    private static string Combine(string baseUrl, string relativePath) =>
        $"{baseUrl.TrimEnd('/')}/{relativePath.TrimStart('/')}";

    private static BookingVehiculoIntegracionDto? MapVehiculo(IntegracionVehiculoDto dto) =>
        new()
        {
            IdVehiculo = dto.IdVehiculo,
            CodigoInterno = dto.CodigoInternoVehiculo ?? string.Empty,
            Marca = dto.NombreMarca ?? string.Empty,
            Modelo = dto.ModeloVehiculo ?? string.Empty,
            PrecioBaseDia = dto.PrecioBaseDia
        };

    private static BookingExtraIntegracionDto? MapExtra(IntegracionExtraDto dto) =>
        new()
        {
            IdExtra = dto.IdExtra,
            Nombre = dto.NombreExtra ?? string.Empty,
            ValorFijo = dto.ValorFijo
        };

    private static BookingLocalizacionIntegracionDto? MapLocalizacion(IntegracionLocalizacionDto dto) =>
        new()
        {
            IdLocalizacion = dto.IdLocalizacion,
            Nombre = dto.NombreLocalizacion ?? string.Empty
        };

    private static BookingClienteIntegracionDto? MapCliente(IntegracionClienteDto dto) =>
        new()
        {
            IdCliente = dto.IdCliente,
            Nombres = dto.Nombres,
            Apellidos = dto.Apellidos,
            TipoIdentificacion = dto.TipoIdentificacion,
            NumeroIdentificacion = dto.NumeroIdentificacion,
            Correo = dto.Correo,
            Telefono = dto.Telefono
        };

    private static BookingConductorIntegracionDto? MapConductor(IntegracionConductorDto dto) =>
        new()
        {
            IdConductor = dto.IdConductor,
            Nombre1 = dto.ConNombre1,
            Nombre2 = dto.ConNombre2,
            Apellido1 = dto.ConApellido1,
            Apellido2 = dto.ConApellido2,
            TipoIdentificacion = dto.TipoIdentificacion,
            NumeroIdentificacion = dto.NumeroIdentificacion,
            EdadConductor = dto.EdadConductor
        };

    private sealed class IntegracionApiResponse<T>
    {
        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }

    private sealed class IntegracionIdResponse
    {
        [JsonPropertyName("idCliente")]
        public int? IdCliente { get; set; }

        [JsonPropertyName("idConductor")]
        public int? IdConductor { get; set; }
    }

    private sealed class IntegracionVehiculoDto
    {
        [JsonPropertyName("idVehiculo")]
        public int IdVehiculo { get; set; }

        [JsonPropertyName("codigoInternoVehiculo")]
        public string? CodigoInternoVehiculo { get; set; }

        [JsonPropertyName("nombreMarca")]
        public string? NombreMarca { get; set; }

        [JsonPropertyName("modeloVehiculo")]
        public string? ModeloVehiculo { get; set; }

        [JsonPropertyName("precioBaseDia")]
        public decimal PrecioBaseDia { get; set; }
    }

    private sealed class IntegracionExtraDto
    {
        [JsonPropertyName("idExtra")]
        public int IdExtra { get; set; }

        [JsonPropertyName("nombreExtra")]
        public string? NombreExtra { get; set; }

        [JsonPropertyName("valorFijo")]
        public decimal ValorFijo { get; set; }
    }

    private sealed class IntegracionLocalizacionDto
    {
        [JsonPropertyName("idLocalizacion")]
        public int IdLocalizacion { get; set; }

        [JsonPropertyName("nombreLocalizacion")]
        public string? NombreLocalizacion { get; set; }
    }

    private sealed class IntegracionClienteDto
    {
        [JsonPropertyName("idCliente")]
        public int IdCliente { get; set; }

        [JsonPropertyName("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [JsonPropertyName("apellidos")]
        public string? Apellidos { get; set; }

        [JsonPropertyName("tipoIdentificacion")]
        public string TipoIdentificacion { get; set; } = string.Empty;

        [JsonPropertyName("numeroIdentificacion")]
        public string NumeroIdentificacion { get; set; } = string.Empty;

        [JsonPropertyName("correo")]
        public string Correo { get; set; } = string.Empty;

        [JsonPropertyName("telefono")]
        public string Telefono { get; set; } = string.Empty;
    }

    private sealed class IntegracionConductorDto
    {
        [JsonPropertyName("idConductor")]
        public int IdConductor { get; set; }

        [JsonPropertyName("conNombre1")]
        public string ConNombre1 { get; set; } = string.Empty;

        [JsonPropertyName("conNombre2")]
        public string? ConNombre2 { get; set; }

        [JsonPropertyName("conApellido1")]
        public string ConApellido1 { get; set; } = string.Empty;

        [JsonPropertyName("conApellido2")]
        public string? ConApellido2 { get; set; }

        [JsonPropertyName("tipoIdentificacion")]
        public string TipoIdentificacion { get; set; } = string.Empty;

        [JsonPropertyName("numeroIdentificacion")]
        public string NumeroIdentificacion { get; set; } = string.Empty;

        [JsonPropertyName("edadConductor")]
        public short EdadConductor { get; set; }
    }
}
