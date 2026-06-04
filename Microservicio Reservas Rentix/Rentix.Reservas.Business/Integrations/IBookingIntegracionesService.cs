namespace Rentix.Reservas.Business.Integrations;

public interface IBookingIntegracionesService
{
    Task<int> ObtenerOCrearClienteAsync(BookingClienteUpsertDto cliente, CancellationToken cancellationToken = default);
    Task<int> ObtenerOCrearConductorAsync(BookingConductorUpsertDto conductor, CancellationToken cancellationToken = default);
    Task<BookingVehiculoIntegracionDto?> ObtenerVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default);
    Task<BookingExtraIntegracionDto?> ObtenerExtraAsync(int idExtra, CancellationToken cancellationToken = default);
    Task<BookingLocalizacionIntegracionDto?> ObtenerLocalizacionAsync(int idLocalizacion, CancellationToken cancellationToken = default);
    Task<BookingClienteIntegracionDto?> ObtenerClienteAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<BookingConductorIntegracionDto?> ObtenerConductorAsync(int idConductor, CancellationToken cancellationToken = default);
}

public sealed class BookingClienteUpsertDto
{
    public string Nombres { get; init; } = string.Empty;
    public string Apellidos { get; init; } = string.Empty;
    public string TipoIdentificacion { get; init; } = string.Empty;
    public string NumeroIdentificacion { get; init; } = string.Empty;
    public string Correo { get; init; } = string.Empty;
    public string Telefono { get; init; } = string.Empty;
}

public sealed class BookingConductorUpsertDto
{
    public string Nombres { get; init; } = string.Empty;
    public string Apellidos { get; init; } = string.Empty;
    public string TipoIdentificacion { get; init; } = string.Empty;
    public string NumeroIdentificacion { get; init; } = string.Empty;
    public string Correo { get; init; } = string.Empty;
    public string Telefono { get; init; } = string.Empty;
    public DateOnly FechaVencimientoLicencia { get; init; }
    public short EdadConductor { get; init; }
}

public sealed class BookingVehiculoIntegracionDto
{
    public int IdVehiculo { get; init; }
    public string CodigoInterno { get; init; } = string.Empty;
    public string Marca { get; init; } = string.Empty;
    public string Modelo { get; init; } = string.Empty;
    public decimal PrecioBaseDia { get; init; }
}

public sealed class BookingExtraIntegracionDto
{
    public int IdExtra { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public decimal ValorFijo { get; init; }
}

public sealed class BookingLocalizacionIntegracionDto
{
    public int IdLocalizacion { get; init; }
    public string Nombre { get; init; } = string.Empty;
}

public sealed class BookingClienteIntegracionDto
{
    public int IdCliente { get; init; }
    public string Nombres { get; init; } = string.Empty;
    public string? Apellidos { get; init; }
    public string TipoIdentificacion { get; init; } = string.Empty;
    public string NumeroIdentificacion { get; init; } = string.Empty;
    public string Correo { get; init; } = string.Empty;
    public string Telefono { get; init; } = string.Empty;
}

public sealed class BookingConductorIntegracionDto
{
    public int IdConductor { get; init; }
    public string Nombre1 { get; init; } = string.Empty;
    public string? Nombre2 { get; init; }
    public string Apellido1 { get; init; } = string.Empty;
    public string? Apellido2 { get; init; }
    public string TipoIdentificacion { get; init; } = string.Empty;
    public string NumeroIdentificacion { get; init; } = string.Empty;
    public short EdadConductor { get; init; }
}
