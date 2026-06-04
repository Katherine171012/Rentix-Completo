namespace Middleware.Rentix.Interno.Business.DTOs.Clientes.Booking;

public sealed class BookingObtenerOCrearClienteRequest
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string TipoIdentificacion { get; set; } = string.Empty;
    public string NumeroIdentificacion { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
}

public sealed class BookingObtenerOCrearConductorRequest
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string TipoIdentificacion { get; set; } = string.Empty;
    public string NumeroIdentificacion { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public DateOnly FechaVencimientoLicencia { get; set; }
    public short EdadConductor { get; set; }
}

public sealed class BookingClienteIdResponse
{
    public int IdCliente { get; set; }
}

public sealed class BookingConductorIdResponse
{
    public int IdConductor { get; set; }
}
