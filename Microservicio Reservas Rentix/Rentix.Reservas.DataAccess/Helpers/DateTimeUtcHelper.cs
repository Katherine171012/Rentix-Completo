namespace Rentix.Reservas.DataAccess.Helpers;

/// <summary>
/// Npgsql exige <see cref="DateTimeKind.Utc"/> en columnas timestamptz.
/// Las fechas JSON sin zona (p. ej. "2026-05-25") llegan como Unspecified.
/// </summary>
public static class DateTimeUtcHelper
{
    public static DateTime EnsureUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
}
