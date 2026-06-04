namespace Middleware.Rentix.Business.Settings;

public sealed class RentixServicesOptions
{
    public const string SectionName = "RentixServices";

    public string CatalogoBaseUrl { get; set; } = string.Empty;
    public string LocalizacionesBaseUrl { get; set; } = string.Empty;
    public string ReservasBaseUrl { get; set; } = string.Empty;
    public string ClientesBaseUrl { get; set; } = string.Empty;

    /// <summary>MS.Seguridad — login JWT (no invocado por el bus en runtime REST).</summary>
    public string SeguridadBaseUrl { get; set; } = string.Empty;

    /// <summary>Clave compartida enviada en X-Internal-Service-Key hacia los microservicios.</summary>
    public string InternalServiceKey { get; set; } = string.Empty;

    public int HttpTimeoutSeconds { get; set; } = 120;
    public int HttpRetryCount { get; set; } = 2;
    public int HttpRetryDelayMilliseconds { get; set; } = 250;
}

public sealed class RentixGrpcOptions
{
    public const string SectionName = "RentixGrpc";

    public bool Enabled { get; set; }
    public string ReservasAddress { get; set; } = string.Empty;
    public bool FallbackToRest { get; set; } = true;
    /// <summary>Tiempo máximo por llamada RPC (no usar 300; REST usa HttpTimeoutSeconds aparte).</summary>
    public int DeadlineSeconds { get; set; } = 30;

    /// <summary>Tiempo máximo para establecer conexión HTTP/2 (Azure).</summary>
    public int ConnectTimeoutSeconds { get; set; } = 15;

    public bool AllowUntrustedCertificates { get; set; }

    /// <summary>Mensaje interno tras PostConfigure (localhost reemplazado por URL REST).</summary>
    public string? ResolutionNote { get; set; }
}

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; }
}
