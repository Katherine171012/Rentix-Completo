using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Business.Clients.Http;

public sealed class ClientesInternoRestClient : RentixHttpClientBase, IClientesInternoRestClient
{
    public ClientesInternoRestClient(
        IHttpClientFactory httpClientFactory,
        IOptions<RentixServicesOptions> options,
        ILogger<ClientesInternoRestClient> logger)
        : base(httpClientFactory, options, logger)
    {
    }

    public async Task<int> ObtenerOCrearClienteAsync(ClienteUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await PostInternoAsync<ClienteUpsertRequest, InternoIdClienteDto>(
            RentixHttpClientNames.Clientes,
            "api/v1.0/interno/clientes/obtener-o-crear",
            request,
            cancellationToken);

        return result.Data!.IdCliente;
    }

    public async Task<int> ObtenerOCrearConductorAsync(ConductorUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await PostInternoAsync<ConductorUpsertRequest, InternoIdConductorDto>(
            RentixHttpClientNames.Clientes,
            "api/v1.0/interno/conductores/obtener-o-crear",
            request,
            cancellationToken);

        return result.Data!.IdConductor;
    }

    private sealed class InternoIdClienteDto
    {
        [JsonPropertyName("idCliente")]
        public int IdCliente { get; set; }
    }

    private sealed class InternoIdConductorDto
    {
        [JsonPropertyName("idConductor")]
        public int IdConductor { get; set; }
    }
}
