using Middleware.Rentix.Business.Exceptions;
using Middleware.Rentix.Business.Validation;

namespace Middleware.Rentix.Tests;

public class BookingFechaValidatorTests
{
    [Fact]
    public void ValidarRango_fecha_fin_anterior_lanza_422()
    {
        var ex = Assert.Throws<BookingValidationException>(() =>
            BookingFechaValidator.ValidarRangoRecogidaDevolucion("2026-06-10", "2026-06-01"));

        Assert.True(ex.EsFechasInvalidas);
    }

    [Fact]
    public void ValidarReserva_fechas_validas_no_lanza()
    {
        BookingFechaValidator.ValidarReserva(new BookingCrearReservaFechas
        {
            FechaInicio = "2026-06-01",
            FechaFin = "2026-06-05",
            HoraInicio = "08:00",
            HoraFin = "18:00"
        });
    }
}
