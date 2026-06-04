namespace Rentix.Reservas.Business.DTOs;

public class ReservaResponse
{
    public int IdReserva { get; set; }
    public Guid ResGuid { get; set; }
    public int ResIdCliente { get; set; }
    public int ResIdVehiculo { get; set; }
    public DateTime ResFechaInicio { get; set; }
    public DateTime ResFechaFin { get; set; }
    public decimal ResPrecioPorDia { get; set; }
    public decimal ResSubtotal { get; set; }
    public decimal ResTotalExtra { get; set; }
    public decimal ResTotal { get; set; }
    public string ResEstado { get; set; } = null!;
    public string? ResObservacion { get; set; }
    public DateTime ResFechaRegistroUtc { get; set; }
    public string? ResCreadoPorUsuario { get; set; }
    public string ResNumeroPublico { get; set; } = null!;
    public DateTime? ResExpiracionPendienteUtc { get; set; }
    public int DiasAlquiler { get; set; }
    public ReservaClienteDetalleResponse? Cliente { get; set; }
    public ReservaVehiculoDetalleResponse? Vehiculo { get; set; }
    public IReadOnlyList<ReservaExtraDetalleResponse> Extras { get; set; } = Array.Empty<ReservaExtraDetalleResponse>();
    public IReadOnlyList<ReservaConductorDetalleResponse> Conductores { get; set; } = Array.Empty<ReservaConductorDetalleResponse>();
}

public class ReservaClienteDetalleResponse
{
    public int IdCliente { get; set; }
    public string NombreCompleto { get; set; } = null!;
    public string TipoIdentificacion { get; set; } = null!;
    public string NumeroIdentificacion { get; set; } = null!;
    public string CorreoElectronico { get; set; } = null!;
    public string Telefono { get; set; } = null!;
}

public class ReservaVehiculoDetalleResponse
{
    public int IdVehiculo { get; set; }
    public string CodigoInternoVehiculo { get; set; } = null!;
    public string PlacaVehiculo { get; set; } = null!;
    public string ModeloVehiculo { get; set; } = null!;
    public string? NombreMarca { get; set; }
    public string? NombreCategoria { get; set; }
    public string? NombreLocalizacion { get; set; }
    public decimal PrecioBaseDia { get; set; }
    public string EstadoVehiculo { get; set; } = null!;
}

public class ReservaExtraDetalleResponse
{
    public int IdReservaXExtra { get; set; }
    public int IdExtra { get; set; }
    public string? NombreExtra { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioPorDia { get; set; }
    public decimal Total { get; set; }
}

public class ReservaConductorDetalleResponse
{
    public int IdConductor { get; set; }
    public string CodigoConductor { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string NumeroLicencia { get; set; } = null!;
    public DateOnly FechaVencimientoLicencia { get; set; }
    public bool RxcEsPrincipal { get; set; }
}

public class CrearReservaRequest
{
    public int ResIdCliente { get; set; }
    public int ResIdVehiculo { get; set; }
    public DateTime ResFechaInicio { get; set; }
    public DateTime ResFechaFin { get; set; }
    public decimal? ResPrecioPorDia { get; set; }
    public string? ResObservacion { get; set; }
    public string? ResCreadoPorUsuario { get; set; }
}

public class ActualizarReservaRequest
{
    public int IdReserva { get; set; }
    public DateTime ResFechaInicio { get; set; }
    public DateTime ResFechaFin { get; set; }
    public decimal ResPrecioPorDia { get; set; }
    public string ResEstado { get; set; } = null!;
    public string? ResObservacion { get; set; }
    public string? ResModificadoPorUsuario { get; set; }
    public string? ResModificadoDesde { get; set; }
}

public class ReservaFiltroRequest
{
    public int? ResIdCliente { get; set; }
    public int? ResIdVehiculo { get; set; }
    public string? ResEstado { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public string? ResCreadoPorUsuario { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ReprogramarReservaRequest
{
    public DateTime ResFechaInicio { get; set; }
    public DateTime ResFechaFin { get; set; }
    public string? ResObservacion { get; set; }
    public string? ResModificadoPorUsuario { get; set; }
}

public class ConfirmarReservaOutcome
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public int? IdFactura { get; set; }
    public string? NumeroFactura { get; set; }
    public IReadOnlyList<string> Errores { get; set; } = Array.Empty<string>();

    public static ConfirmarReservaOutcome Ok(int idFactura, string numeroFactura, string mensaje) => new()
    {
        Exito = true,
        Mensaje = mensaje,
        IdFactura = idFactura,
        NumeroFactura = numeroFactura,
        Errores = Array.Empty<string>()
    };

    public static ConfirmarReservaOutcome Fail(string mensaje, IReadOnlyList<string>? errores = null) => new()
    {
        Exito = false,
        Mensaje = mensaje,
        Errores = errores ?? Array.Empty<string>()
    };
}
