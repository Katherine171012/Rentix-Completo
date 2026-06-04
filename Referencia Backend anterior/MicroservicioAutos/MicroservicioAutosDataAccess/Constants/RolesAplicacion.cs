namespace MicroservicioAutosDataAccess.Constants
{
    /// <summary>
    /// Valores que deben coincidir con el claim de rol en el JWT.
    /// El login normaliza el nombre de rol a mayúsculas antes de emitir el token.
    /// </summary>
    public static class RolesAplicacion
    {
        // Rol administrativo canónico.
        public const string Admin = "ADMINISTRADOR";

        // Alias legacy para compatibilidad con datos/tokens existentes.
        public const string AdminLegacy = "ADMIN";

        public const string Vendedor = "VENDEDOR";
        public const string Cliente = "CLIENTE";

        // CSV para atributos [Authorize(Roles=...)].
        public const string AdminCsv = "ADMINISTRADOR,ADMIN";
        public const string AdminOVendedorCsv = "ADMINISTRADOR,ADMIN,VENDEDOR";
        public const string AdminOVendedorOClienteCsv = "ADMINISTRADOR,ADMIN,VENDEDOR,CLIENTE";
    }
}
