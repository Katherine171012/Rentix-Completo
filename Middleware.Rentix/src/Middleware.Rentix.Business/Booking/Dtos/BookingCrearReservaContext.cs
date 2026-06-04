namespace Middleware.Rentix.Business.Booking.Dtos;

/// <summary>Datos pre-resueltos en middleware para confirmación gRPC (cliente/conductores/vehículo).</summary>
public sealed class BookingCrearReservaContext
{
    public int IdCliente { get; init; }
    public IReadOnlyList<BookingConductorResueltoDto> Conductores { get; init; } = Array.Empty<BookingConductorResueltoDto>();
    public BookingVehiculoResumenDto Vehiculo { get; init; } = new();
}

public sealed class BookingConductorResueltoDto
{
    public int IdConductor { get; init; }
    public bool EsPrincipal { get; init; }
}
