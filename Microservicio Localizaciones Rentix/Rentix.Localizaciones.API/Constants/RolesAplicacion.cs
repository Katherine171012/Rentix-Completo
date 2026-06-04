namespace Rentix.Localizaciones.API.Constants;

/// <summary>Valores que deben coincidir con el claim de rol en el JWT.</summary>
public static class RolesAplicacion
{
    public const string Admin = "ADMINISTRADOR";
    public const string AdminLegacy = "ADMIN";
    public const string Vendedor = "VENDEDOR";
    public const string Cliente = "CLIENTE";
    public const string AdminCsv = "ADMINISTRADOR,ADMIN";
    public const string AdminOVendedorCsv = "ADMINISTRADOR,ADMIN,VENDEDOR";
    public const string AdminOVendedorOClienteCsv = "ADMINISTRADOR,ADMIN,VENDEDOR,CLIENTE";
}
