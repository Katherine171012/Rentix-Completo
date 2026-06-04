namespace Rentix.Seguridad.DataAccess.Constants;

/// <summary>
/// Tipos de columna PostgreSQL alineados con Npgsql 6+ y <see cref="DateTime"/> UTC (Kind=Utc).
/// </summary>
public static class PostgresColumnTypes
{
    public const string Timestamptz = "timestamp with time zone";
}
