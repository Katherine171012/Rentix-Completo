namespace MicroservicioAutosDataAccess.Constants
{
    /// <summary>Estados permitidos para <c>estado_vehiculo</c>.</summary>
    public static class VehiculoEstados
    {
        public const string Activo = "ACT";
        public const string Inactivo = "INA";

        public static bool EsInactivo(string? estado) =>
            string.Equals(estado, Inactivo, StringComparison.OrdinalIgnoreCase);

        public static bool EsActivo(string? estado) =>
            string.Equals(estado, Activo, StringComparison.OrdinalIgnoreCase);

        public static bool EsEstadoDisponibleParaBusqueda(string? estado) =>
            EsActivo(estado);

        /// <summary>Vehículo que sigue contando para restricciones de catálogo (marca/categoría): estado ACT.</summary>
        public static bool EsOperativoParaRestriccionCatalogo(string? estado) =>
            EsActivo(estado);

        public static bool EsEstadoValido(string? estado) =>
            EsActivo(estado) || EsInactivo(estado);

        public static string Normalizar(string? estado)
        {
            return estado?.Trim().ToUpperInvariant() ?? string.Empty;
        }
    }
}
