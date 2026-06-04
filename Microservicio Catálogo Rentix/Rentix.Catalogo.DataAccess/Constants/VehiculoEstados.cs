namespace Rentix.Catalogo.DataAccess.Constants;

public static class VehiculoEstados
{
    public const string Activo = "ACT";
    public const string Inactivo = "INA";

    public static bool EsInactivo(string? estado) =>
        string.Equals(estado, Inactivo, StringComparison.OrdinalIgnoreCase);

    public static bool EsActivo(string? estado) =>
        string.Equals(estado, Activo, StringComparison.OrdinalIgnoreCase);

    public static bool EsEstadoValido(string? estado) =>
        EsActivo(estado) || EsInactivo(estado);

    public static string Normalizar(string? estado) =>
        estado?.Trim().ToUpperInvariant() ?? string.Empty;
}
