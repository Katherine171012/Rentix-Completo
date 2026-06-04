namespace Middleware.Rentix.Interno.Business.Settings;

public sealed class RentixInternoGrpcOptions
{
    public const string SectionName = "RentixInternoGrpc";

    public bool Enabled { get; set; }
    public string ReservasAddress { get; set; } = string.Empty;
    public bool FallbackToRest { get; set; } = true;
    public int DeadlineSeconds { get; set; } = 30;
    public int ConnectTimeoutSeconds { get; set; } = 15;
    public bool AllowUntrustedCertificates { get; set; }
    public string? ResolutionNote { get; set; }
}
