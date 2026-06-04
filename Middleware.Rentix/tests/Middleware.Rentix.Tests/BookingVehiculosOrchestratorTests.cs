using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Clients.Http;
using Middleware.Rentix.Business.Orchestrators;
using Moq;

namespace Middleware.Rentix.Tests;

public class BookingVehiculosOrchestratorTests
{
    [Fact]
    public async Task Buscar_enriquece_disponible_desde_reservas()
    {
        var catalogo = new Mock<ICatalogoBookingRestClient>();
        var reservas = new Mock<IReservasBookingRestClient>();

        catalogo.Setup(c => c.BuscarVehiculosAsync(
                It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(DownstreamResult<BookingVehiculosListaDataDto>.Ok(200, "ok", new BookingVehiculosListaDataDto
            {
                Vehiculos =
                [
                    new BookingVehiculoListaItemDto
                    {
                        IdVehiculo = 10,
                        Disponibilidad = new BookingDisponibilidadRangoDto { Disponible = true }
                    }
                ]
            }));

        reservas.Setup(r => r.VerificarDisponibilidadAsync(
                10, 1, "2026-06-01", "2026-06-05", It.IsAny<CancellationToken>()))
            .ReturnsAsync(DownstreamResult<BookingDisponibilidadDataDto>.Ok(200, "ok", new BookingDisponibilidadDataDto
            {
                Disponibilidad = new BookingDisponibilidadRangoDto { Disponible = false }
            }));

        var sut = new BookingVehiculosOrchestrator(catalogo.Object, reservas.Object);
        var result = await sut.BuscarConDisponibilidadRealAsync(1, "2026-06-01", "2026-06-05", null, null, null, null, 1, 0);

        Assert.True(result.IsSuccess);
        Assert.False(result.Data!.Vehiculos[0].Disponibilidad.Disponible);
    }
}
