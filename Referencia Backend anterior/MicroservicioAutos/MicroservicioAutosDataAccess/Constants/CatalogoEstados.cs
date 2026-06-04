namespace MicroservicioAutosDataAccess.Constants
{
    /// <summary>Estados ACT/INA para tablas maestras (país, ciudad, marca, categoría, extra).</summary>
    public static class CatalogoEstados
    {
        public const string Activo = "ACT";

        public const string Inactivo = "INA";

        public static bool EsActivo(string? estado) =>
            string.Equals(estado, Activo, StringComparison.OrdinalIgnoreCase);
    }
}
