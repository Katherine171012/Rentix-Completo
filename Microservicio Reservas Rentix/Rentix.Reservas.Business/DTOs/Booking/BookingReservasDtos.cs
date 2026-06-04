using System.Text.Json.Serialization;

namespace Rentix.Reservas.Business.DTOs.Booking;

public sealed class BookingDisponibilidadDataDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; init; }

    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; init; }

    [JsonPropertyName("disponibilidad")]
    public BookingDisponibilidadRangoDto Disponibilidad { get; init; } = null!;
}

public sealed class BookingDisponibilidadRangoDto
{
    [JsonPropertyName("fechaRecogida")]
    public string FechaRecogida { get; init; } = string.Empty;

    [JsonPropertyName("fechaDevolucion")]
    public string FechaDevolucion { get; init; } = string.Empty;

    [JsonPropertyName("disponible")]
    public bool Disponible { get; init; }
}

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
    public BookingPersonaRequestDto Cliente { get; set; } = null!;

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
    public string CodigoReserva { get; init; } = string.Empty;

    [JsonPropertyName("estadoReserva")]
    public string EstadoReserva { get; init; } = string.Empty;

    [JsonPropertyName("fechaReservaUtc")]
    public string FechaReservaUtc { get; init; } = string.Empty;

    [JsonPropertyName("vehiculo")]
    public BookingVehiculoResumenDto Vehiculo { get; init; } = null!;

    [JsonPropertyName("fechaInicio")]
    public string FechaInicio { get; init; } = string.Empty;

    [JsonPropertyName("fechaFin")]
    public string FechaFin { get; init; } = string.Empty;

    [JsonPropertyName("horaInicio")]
    public string HoraInicio { get; init; } = string.Empty;

    [JsonPropertyName("horaFin")]
    public string HoraFin { get; init; } = string.Empty;

    [JsonPropertyName("cantidadDias")]
    public int CantidadDias { get; init; }

    [JsonPropertyName("subtotalVehiculo")]
    public decimal SubtotalVehiculo { get; init; }

    [JsonPropertyName("subtotalExtras")]
    public decimal SubtotalExtras { get; init; }

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; init; }

    [JsonPropertyName("iva")]
    public decimal Iva { get; init; }

    [JsonPropertyName("total")]
    public decimal Total { get; init; }

    [JsonPropertyName("_links")]
    public BookingReservaLinksDto Links { get; init; } = null!;
}

public sealed class BookingConsultaReservaDataDto
{
    [JsonPropertyName("codigoReserva")]
    public string CodigoReserva { get; init; } = string.Empty;

    [JsonPropertyName("estadoReserva")]
    public string EstadoReserva { get; init; } = string.Empty;

    [JsonPropertyName("origenCanalReserva")]
    public string OrigenCanalReserva { get; init; } = string.Empty;

    [JsonPropertyName("fechaReservaUtc")]
    public string? FechaReservaUtc { get; init; }

    [JsonPropertyName("fechaConfirmacionUtc")]
    public string? FechaConfirmacionUtc { get; init; }

    [JsonPropertyName("fechaCancelacionUtc")]
    public string? FechaCancelacionUtc { get; init; }

    [JsonPropertyName("motivoCancelacion")]
    public string? MotivoCancelacion { get; init; }

    [JsonPropertyName("observaciones")]
    public string? Observaciones { get; init; }

    [JsonPropertyName("vehiculo")]
    public BookingVehiculoResumenDto Vehiculo { get; init; } = null!;

    [JsonPropertyName("localizacionRecogida")]
    public BookingLocalizacionResumenDto LocalizacionRecogida { get; init; } = null!;

    [JsonPropertyName("localizacionDevolucion")]
    public BookingLocalizacionResumenDto LocalizacionDevolucion { get; init; } = null!;

    [JsonPropertyName("fechaInicio")]
    public string FechaInicio { get; init; } = string.Empty;

    [JsonPropertyName("fechaFin")]
    public string FechaFin { get; init; } = string.Empty;

    [JsonPropertyName("horaInicio")]
    public string HoraInicio { get; init; } = string.Empty;

    [JsonPropertyName("horaFin")]
    public string HoraFin { get; init; } = string.Empty;

    [JsonPropertyName("cantidadDias")]
    public int CantidadDias { get; init; }

    [JsonPropertyName("cliente")]
    public BookingPersonaResponseDto Cliente { get; init; } = null!;

    [JsonPropertyName("conductores")]
    public List<BookingConductorConsultaDto> Conductores { get; init; } = new();

    [JsonPropertyName("extras")]
    public List<BookingExtraDetalleDto> Extras { get; init; } = new();

    [JsonPropertyName("subtotalVehiculo")]
    public decimal SubtotalVehiculo { get; init; }

    [JsonPropertyName("subtotalExtras")]
    public decimal SubtotalExtras { get; init; }

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; init; }

    [JsonPropertyName("iva")]
    public decimal Iva { get; init; }

    [JsonPropertyName("total")]
    public decimal Total { get; init; }

    [JsonPropertyName("_links")]
    public BookingReservaConsultaLinksDto Links { get; init; } = null!;
}

public sealed class BookingVehiculoResumenDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; init; }

    [JsonPropertyName("codigoInterno")]
    public string CodigoInterno { get; init; } = string.Empty;

    [JsonPropertyName("marca")]
    public string Marca { get; init; } = string.Empty;

    [JsonPropertyName("modelo")]
    public string Modelo { get; init; } = string.Empty;
}

public sealed class BookingLocalizacionResumenDto
{
    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; init; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;
}

public class BookingPersonaResponseDto
{
    [JsonPropertyName("nombres")]
    public string Nombres { get; init; } = string.Empty;

    [JsonPropertyName("apellidos")]
    public string Apellidos { get; init; } = string.Empty;

    [JsonPropertyName("tipoIdentificacion")]
    public string TipoIdentificacion { get; init; } = string.Empty;

    [JsonPropertyName("numeroIdentificacion")]
    public string NumeroIdentificacion { get; init; } = string.Empty;

    [JsonPropertyName("correo")]
    public string Correo { get; init; } = string.Empty;

    [JsonPropertyName("telefono")]
    public string Telefono { get; init; } = string.Empty;
}

public sealed class BookingConductorConsultaDto
{
    [JsonPropertyName("nombres")]
    public string Nombres { get; init; } = string.Empty;

    [JsonPropertyName("apellidos")]
    public string Apellidos { get; init; } = string.Empty;

    [JsonPropertyName("tipoIdentificacion")]
    public string TipoIdentificacion { get; init; } = string.Empty;

    [JsonPropertyName("numeroIdentificacion")]
    public string NumeroIdentificacion { get; init; } = string.Empty;

    [JsonPropertyName("edadConductor")]
    public int EdadConductor { get; init; }

    [JsonPropertyName("esPrincipal")]
    public bool EsPrincipal { get; init; }
}

public sealed class BookingExtraDetalleDto
{
    [JsonPropertyName("idExtra")]
    public int IdExtra { get; init; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;

    [JsonPropertyName("cantidad")]
    public int Cantidad { get; init; }

    [JsonPropertyName("valorUnitario")]
    public decimal ValorUnitario { get; init; }

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; init; }
}

public sealed class BookingHrefDto
{
    [JsonPropertyName("href")]
    public string Href { get; init; } = string.Empty;
}

public sealed class BookingReservaLinksDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; init; } = null!;

    [JsonPropertyName("cancelar")]
    public BookingHrefDto Cancelar { get; init; } = null!;
}

public sealed class BookingReservaConsultaLinksDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; init; } = null!;

    [JsonPropertyName("factura")]
    public BookingHrefDto Factura { get; init; } = null!;

    [JsonPropertyName("cancelar")]
    public BookingHrefDto Cancelar { get; init; } = null!;
}
