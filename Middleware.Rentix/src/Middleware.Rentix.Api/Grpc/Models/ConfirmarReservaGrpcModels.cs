namespace Middleware.Rentix.Api.Grpc.Models;

/// <summary>Modelo conceptual alineado con ConfirmarReservaRequest (reservas.proto). Sustituir por tipos generados en fase gRPC.</summary>
public sealed class ConfirmarReservaGrpcRequest
{
    public string CodigoReserva { get; init; } = string.Empty;
    public int IdCliente { get; init; }
    public int IdVehiculo { get; init; }
    public int IdLocalizacionRecogida { get; init; }
    public int IdLocalizacionDevolucion { get; init; }
    public string FechaRecogida { get; init; } = string.Empty;
    public string HoraRecogida { get; init; } = string.Empty;
    public string FechaDevolucion { get; init; } = string.Empty;
    public string HoraDevolucion { get; init; } = string.Empty;
    public string? Observaciones { get; init; }
    public string OrigenCanalReserva { get; init; } = "BOOKING";
    public double SubtotalVehiculo { get; init; }
    public double SubtotalExtras { get; init; }
    public double SubtotalReserva { get; init; }
    public double ValorIva { get; init; }
    public double TotalReserva { get; init; }
    public string CreadoPorUsuario { get; init; } = "BOOKING_V2";
    public string ServicioOrigen { get; init; } = "BOOKING_V2";
    public IReadOnlyList<ConductorGrpcModel> Conductores { get; init; } = Array.Empty<ConductorGrpcModel>();
    public IReadOnlyList<ExtraGrpcModel> Extras { get; init; } = Array.Empty<ExtraGrpcModel>();
    public string CodigoInternoVehiculo { get; init; } = string.Empty;
    public string NombreMarca { get; init; } = string.Empty;
    public string NombreModelo { get; init; } = string.Empty;
}

public sealed class ConductorGrpcModel
{
    public int IdConductor { get; init; }
    public string TipoConductor { get; init; } = string.Empty;
    public bool EsPrincipal { get; init; }
    public string EstadoReservaConductor { get; init; } = "ACT";
}

public sealed class ExtraGrpcModel
{
    public int IdExtra { get; init; }
    public int Cantidad { get; init; }
    public double ValorUnitario { get; init; }
    public double Subtotal { get; init; }
}

public sealed class ConfirmarReservaGrpcResult
{
    public bool Exito { get; init; }
    public string Mensaje { get; init; } = string.Empty;
    public string? CodigoError { get; init; }
    public string? CodigoReserva { get; init; }
    public string? EstadoReserva { get; init; }
    public string? NumeroFactura { get; init; }
    public double Total { get; init; }
}
