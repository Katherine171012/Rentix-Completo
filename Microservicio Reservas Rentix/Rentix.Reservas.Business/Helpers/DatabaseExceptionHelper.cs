using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Rentix.Reservas.Business.Helpers;

public static class DatabaseExceptionHelper
{
    public static string Describe(Exception exception)
    {
        var parts = new List<string>();
        var current = exception;
        var depth = 0;

        while (current is not null && depth < 8)
        {
            if (current is PostgresException pg)
            {
                parts.Add(
                    $"Postgres SqlState={pg.SqlState} Constraint={pg.ConstraintName} Table={pg.TableName} Column={pg.ColumnName} Detail={pg.Detail} Message={pg.MessageText}");
            }
            else if (!string.IsNullOrWhiteSpace(current.Message))
            {
                parts.Add($"{current.GetType().Name}: {current.Message}");
            }

            current = current.InnerException;
            depth++;
        }

        return parts.Count == 0 ? exception.Message : string.Join(" | ", parts);
    }

    public static bool TryGetPostgresException(Exception exception, out PostgresException postgresException)
    {
        postgresException = null!;
        var current = exception;
        while (current is not null)
        {
            if (current is PostgresException pg)
            {
                postgresException = pg;
                return true;
            }

            current = current.InnerException;
        }

        return false;
    }

    public static bool IsNpgsqlDateTimeKindError(Exception exception)
    {
        var current = exception;
        while (current is not null)
        {
            if (current is ArgumentException arg &&
                arg.Message.Contains("DateTime with Kind=Unspecified", StringComparison.OrdinalIgnoreCase))
                return true;

            current = current.InnerException;
        }

        return false;
    }

    public static string MapDbUpdateMessage(DbUpdateException exception)
    {
        if (IsNpgsqlDateTimeKindError(exception))
            return "Las fechas de la reserva deben persistirse en UTC. Revise ResFechaInicio y ResFechaFin (formato ISO con zona o fecha válida).";

        if (TryGetPostgresException(exception, out var pg))
        {
            return pg.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation =>
                    $"Violación de unicidad ({pg.ConstraintName ?? "índice único"}): {pg.Detail ?? pg.MessageText}",
                PostgresErrorCodes.ForeignKeyViolation =>
                    $"Violación de clave foránea ({pg.ConstraintName ?? "FK"}): {pg.Detail ?? pg.MessageText}",
                PostgresErrorCodes.NotNullViolation =>
                    $"Campo obligatorio sin valor ({pg.ColumnName ?? "columna"}): {pg.Detail ?? pg.MessageText}",
                PostgresErrorCodes.CheckViolation =>
                    $"Restricción CHECK ({pg.ConstraintName ?? "check"}): {pg.Detail ?? pg.MessageText}",
                _ => $"Error PostgreSQL {pg.SqlState}: {pg.MessageText}"
            };
        }

        return Describe(exception);
    }
}
