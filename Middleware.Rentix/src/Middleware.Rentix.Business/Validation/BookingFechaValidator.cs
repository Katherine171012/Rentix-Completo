using System.Globalization;
using Middleware.Rentix.Business.Exceptions;

namespace Middleware.Rentix.Business.Validation;

public static class BookingFechaValidator
{
    public static void ValidarRangoRecogidaDevolucion(string? fechaRecogida, string? fechaDevolucion)
    {
        if (string.IsNullOrWhiteSpace(fechaRecogida) || string.IsNullOrWhiteSpace(fechaDevolucion))
            throw new BookingValidationException("Parámetros de fecha inválidos");

        if (!TryParseFechaIso(fechaRecogida, out var inicio) || !TryParseFechaIso(fechaDevolucion, out var fin))
            throw new BookingValidationException("Fechas Inválidas", esFechasInvalidas: true);

        if (fin.Date < inicio.Date)
            throw new BookingValidationException("Fechas Inválidas", esFechasInvalidas: true);
    }

    public static void ValidarReserva(BookingCrearReservaFechas fechas)
    {
        if (string.IsNullOrWhiteSpace(fechas.FechaInicio) || string.IsNullOrWhiteSpace(fechas.FechaFin))
            throw new BookingValidationException("Parámetros de fecha inválidos");

        if (!TryParseFechaIso(fechas.FechaInicio, out var inicio) || !TryParseFechaIso(fechas.FechaFin, out var fin))
            throw new BookingValidationException("Fechas Inválidas", esFechasInvalidas: true);

        if (fin.Date < inicio.Date)
            throw new BookingValidationException("Fechas Inválidas", esFechasInvalidas: true);

        if (string.IsNullOrWhiteSpace(fechas.HoraInicio) || string.IsNullOrWhiteSpace(fechas.HoraFin))
            throw new BookingValidationException("Parámetros de hora inválidos");

        if (!TimeOnly.TryParse(fechas.HoraInicio, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new BookingValidationException("Parámetros de hora inválidos");

        if (!TimeOnly.TryParse(fechas.HoraFin, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new BookingValidationException("Parámetros de hora inválidos");
    }

    private static bool TryParseFechaIso(string raw, out DateTime fecha)
    {
        if (DateOnly.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateOnly))
        {
            fecha = dateOnly.ToDateTime(TimeOnly.MinValue);
            return true;
        }

        return DateTime.TryParse(
            raw,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out fecha);
    }
}

public sealed class BookingCrearReservaFechas
{
    public string FechaInicio { get; init; } = string.Empty;
    public string FechaFin { get; init; } = string.Empty;
    public string HoraInicio { get; init; } = string.Empty;
    public string HoraFin { get; init; } = string.Empty;
}
