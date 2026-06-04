using System.Text.Json.Serialization;

namespace Middleware.Rentix.Business.Booking.Dtos;

public sealed class BookingCrearReservaRequestDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; set; }

    [JsonPropertyName("idLocalizacionRecogida")]
    public int IdLocalizacionRecogida { get; set; }

    [JsonPropertyName("idLocalizacionDevolucion")]
    public int IdLocalizacionDevolucion { get; set; }

    [JsonPropertyName("fechaInicio")]
    public string FechaInicio { get; set; } = string.Empty;

    [JsonPropertyName("fechaFin")]
    public string FechaFin { get; set; } = string.Empty;

    [JsonPropertyName("horaInicio")]
    public string HoraInicio { get; set; } = string.Empty;

    [JsonPropertyName("horaFin")]
    public string HoraFin { get; set; } = string.Empty;

    [JsonPropertyName("observaciones")]
    public string? Observaciones { get; set; }

    [JsonPropertyName("cliente")]
    public BookingPersonaRequestDto Cliente { get; set; } = new();

    [JsonPropertyName("conductores")]
    public List<BookingConductorRequestDto> Conductores { get; set; } = new();

    [JsonPropertyName("extras")]
    public List<BookingExtraLineaRequestDto>? Extras { get; set; }
}

public class BookingPersonaRequestDto
{
    [JsonPropertyName("nombres")]
    public string Nombres { get; set; } = string.Empty;

    [JsonPropertyName("apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [JsonPropertyName("tipoIdentificacion")]
    public string TipoIdentificacion { get; set; } = string.Empty;

    [JsonPropertyName("numeroIdentificacion")]
    public string NumeroIdentificacion { get; set; } = string.Empty;

    [JsonPropertyName("correo")]
    public string Correo { get; set; } = string.Empty;

    [JsonPropertyName("telefono")]
    public string Telefono { get; set; } = string.Empty;
}

public sealed class BookingConductorRequestDto : BookingPersonaRequestDto
{
    [JsonPropertyName("fechaVencimientoLicencia")]
    public string FechaVencimientoLicencia { get; set; } = string.Empty;

    [JsonPropertyName("edadConductor")]
    public int EdadConductor { get; set; }

    [JsonPropertyName("esPrincipal")]
    public bool EsPrincipal { get; set; }
}

public sealed class BookingExtraLineaRequestDto
{
    [JsonPropertyName("idExtra")]
    public int IdExtra { get; set; }

    [JsonPropertyName("cantidad")]
    public int Cantidad { get; set; }
}

public sealed class BookingCrearReservaDataDto
{
    [JsonPropertyName("codigoReserva")]
    public string CodigoReserva { get; set; } = string.Empty;

    [JsonPropertyName("estadoReserva")]
    public string EstadoReserva { get; set; } = string.Empty;

    [JsonPropertyName("fechaReservaUtc")]
    public string FechaReservaUtc { get; set; } = string.Empty;

    [JsonPropertyName("vehiculo")]
    public BookingVehiculoResumenDto Vehiculo { get; set; } = new();

    [JsonPropertyName("fechaInicio")]
    public string FechaInicio { get; set; } = string.Empty;

    [JsonPropertyName("fechaFin")]
    public string FechaFin { get; set; } = string.Empty;

    [JsonPropertyName("horaInicio")]
    public string HoraInicio { get; set; } = string.Empty;

    [JsonPropertyName("horaFin")]
    public string HoraFin { get; set; } = string.Empty;

    [JsonPropertyName("cantidadDias")]
    public int CantidadDias { get; set; }

    [JsonPropertyName("subtotalVehiculo")]
    public decimal SubtotalVehiculo { get; set; }

    [JsonPropertyName("subtotalExtras")]
    public decimal SubtotalExtras { get; set; }

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; set; }

    [JsonPropertyName("iva")]
    public decimal Iva { get; set; }

    [JsonPropertyName("total")]
    public decimal Total { get; set; }

    [JsonPropertyName("_links")]
    public BookingReservaLinksDto Links { get; set; } = new();
}

public sealed class BookingConsultaReservaDataDto
{
    [JsonPropertyName("codigoReserva")]
    public string CodigoReserva { get; set; } = string.Empty;

    [JsonPropertyName("estadoReserva")]
    public string EstadoReserva { get; set; } = string.Empty;

    [JsonPropertyName("origenCanalReserva")]
    public string OrigenCanalReserva { get; set; } = string.Empty;

    [JsonPropertyName("fechaReservaUtc")]
    public string? FechaReservaUtc { get; set; }

    [JsonPropertyName("fechaConfirmacionUtc")]
    public string? FechaConfirmacionUtc { get; set; }

    [JsonPropertyName("fechaCancelacionUtc")]
    public string? FechaCancelacionUtc { get; set; }

    [JsonPropertyName("motivoCancelacion")]
    public string? MotivoCancelacion { get; set; }

    [JsonPropertyName("observaciones")]
    public string? Observaciones { get; set; }

    [JsonPropertyName("vehiculo")]
    public BookingVehiculoResumenDto Vehiculo { get; set; } = new();

    [JsonPropertyName("localizacionRecogida")]
    public BookingLocalizacionResumenDto LocalizacionRecogida { get; set; } = new();

    [JsonPropertyName("localizacionDevolucion")]
    public BookingLocalizacionResumenDto LocalizacionDevolucion { get; set; } = new();

    [JsonPropertyName("fechaInicio")]
    public string FechaInicio { get; set; } = string.Empty;

    [JsonPropertyName("fechaFin")]
    public string FechaFin { get; set; } = string.Empty;

    [JsonPropertyName("horaInicio")]
    public string HoraInicio { get; set; } = string.Empty;

    [JsonPropertyName("horaFin")]
    public string HoraFin { get; set; } = string.Empty;

    [JsonPropertyName("cantidadDias")]
    public int CantidadDias { get; set; }

    [JsonPropertyName("cliente")]
    public BookingPersonaResponseDto Cliente { get; set; } = new();

    [JsonPropertyName("conductores")]
    public List<BookingConductorConsultaDto> Conductores { get; set; } = new();

    [JsonPropertyName("extras")]
    public List<BookingExtraDetalleDto> Extras { get; set; } = new();

    [JsonPropertyName("subtotalVehiculo")]
    public decimal SubtotalVehiculo { get; set; }

    [JsonPropertyName("subtotalExtras")]
    public decimal SubtotalExtras { get; set; }

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; set; }

    [JsonPropertyName("iva")]
    public decimal Iva { get; set; }

    [JsonPropertyName("total")]
    public decimal Total { get; set; }

    [JsonPropertyName("_links")]
    public BookingReservaConsultaLinksDto Links { get; set; } = new();
}

public sealed class BookingVehiculoResumenDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; set; }

    [JsonPropertyName("codigoInterno")]
    public string CodigoInterno { get; set; } = string.Empty;

    [JsonPropertyName("marca")]
    public string Marca { get; set; } = string.Empty;

    [JsonPropertyName("modelo")]
    public string Modelo { get; set; } = string.Empty;
}

public sealed class BookingLocalizacionResumenDto
{
    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
}

public class BookingPersonaResponseDto
{
    [JsonPropertyName("nombres")]
    public string Nombres { get; set; } = string.Empty;

    [JsonPropertyName("apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [JsonPropertyName("tipoIdentificacion")]
    public string TipoIdentificacion { get; set; } = string.Empty;

    [JsonPropertyName("numeroIdentificacion")]
    public string NumeroIdentificacion { get; set; } = string.Empty;

    [JsonPropertyName("correo")]
    public string Correo { get; set; } = string.Empty;

    [JsonPropertyName("telefono")]
    public string Telefono { get; set; } = string.Empty;
}

public sealed class BookingConductorConsultaDto
{
    [JsonPropertyName("nombres")]
    public string Nombres { get; set; } = string.Empty;

    [JsonPropertyName("apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [JsonPropertyName("tipoIdentificacion")]
    public string TipoIdentificacion { get; set; } = string.Empty;

    [JsonPropertyName("numeroIdentificacion")]
    public string NumeroIdentificacion { get; set; } = string.Empty;

    [JsonPropertyName("edadConductor")]
    public int EdadConductor { get; set; }

    [JsonPropertyName("esPrincipal")]
    public bool EsPrincipal { get; set; }
}

public sealed class BookingExtraDetalleDto
{
    [JsonPropertyName("idExtra")]
    public int IdExtra { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("cantidad")]
    public int Cantidad { get; set; }

    [JsonPropertyName("valorUnitario")]
    public decimal ValorUnitario { get; set; }

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; set; }
}

public sealed class BookingReservaLinksDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; set; } = new();

    [JsonPropertyName("cancelar")]
    public BookingHrefDto Cancelar { get; set; } = new();
}

public sealed class BookingReservaConsultaLinksDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; set; } = new();

    [JsonPropertyName("factura")]
    public BookingHrefDto Factura { get; set; } = new();

    [JsonPropertyName("cancelar")]
    public BookingHrefDto Cancelar { get; set; } = new();
}
