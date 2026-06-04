using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace Rentix.Reservas.API.Configuration;

/// <summary>
/// Development: REST en 5157 (HTTP/1), gRPC h2c en 5159 (HTTP/2).
/// Production/Azure: no abre puertos extra (evita conflicto con ASPNETCORE_URLS/PORT);
/// solo fuerza Http1AndHttp2 en el endpoint que ya define el App Service.
/// </summary>
public static class KestrelEndpointConfiguration
{
    public const int DevelopmentRestPort = 5157;
    public const int DevelopmentGrpcPort = 5159;
    public const int DefaultProductionPort = 8080;

    public static void ConfigureEndpoints(WebHostBuilderContext context, KestrelServerOptions serverOptions)
    {
        if (context.HostingEnvironment.IsDevelopment())
        {
            serverOptions.ListenLocalhost(DevelopmentRestPort, listenOptions =>
                listenOptions.Protocols = HttpProtocols.Http1);

            serverOptions.ListenLocalhost(DevelopmentGrpcPort, listenOptions =>
                listenOptions.Protocols = HttpProtocols.Http2);
            return;
        }

        // Azure ya define http://+:8080 vía ASPNETCORE_URLS / PORT.
        // ListenAnyIP adicional provocaba "Address already in use" y Application Error.
        serverOptions.ConfigureEndpointDefaults(listenOptions =>
            listenOptions.Protocols = HttpProtocols.Http1AndHttp2);
    }

    public static int ResolveProductionPort()
    {
        var candidates = new[]
        {
            Environment.GetEnvironmentVariable("PORT"),
            Environment.GetEnvironmentVariable("WEBSITES_PORT"),
            FirstUrlFromList(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")),
        };

        foreach (var candidate in candidates)
        {
            if (TryParsePort(candidate, out var port))
                return port;
        }

        return DefaultProductionPort;
    }

    private static string? FirstUrlFromList(string? urls)
    {
        if (string.IsNullOrWhiteSpace(urls))
            return null;

        return urls.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .FirstOrDefault();
    }

    private static bool TryParsePort(string? value, out int port)
    {
        port = 0;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var trimmed = value.Trim();
        if (int.TryParse(trimmed, out port) && port > 0)
            return true;

        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) && uri.Port > 0)
        {
            port = uri.Port;
            return true;
        }

        var lastColon = trimmed.LastIndexOf(':');
        if (lastColon >= 0 && int.TryParse(trimmed[(lastColon + 1)..], out port) && port > 0)
            return true;

        return false;
    }
}
