namespace MicroservicioAutosDataAccess.Constants
{
    /// <summary>Valores de <c>cli_estado</c> en tabla cliente.</summary>
    public static class ClienteEstados
    {
        public const string Activo = "ACT";
        public const string ActivoLegacy = "ACTIVO";

        public const string Inactivo = "INA";
        public const string InactivoLegacy = "INACTIVO";

        public static bool EsActivo(string? estado) =>
            string.Equals(estado, Activo, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(estado, ActivoLegacy, StringComparison.OrdinalIgnoreCase);

        public static bool EsInactivo(string? estado) =>
            string.Equals(estado, Inactivo, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(estado, InactivoLegacy, StringComparison.OrdinalIgnoreCase);

        public static string Normalizar(string? estado)
        {
            var e = estado?.Trim().ToUpperInvariant() ?? string.Empty;
            return e switch
            {
                Activo => Activo,
                ActivoLegacy => Activo,
                Inactivo => Inactivo,
                InactivoLegacy => Inactivo,
                _ => e
            };
        }
    }
}
