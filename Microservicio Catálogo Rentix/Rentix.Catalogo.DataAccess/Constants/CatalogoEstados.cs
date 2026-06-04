namespace Rentix.Catalogo.DataAccess.Constants;

public static class CatalogoEstados
{
    public const string Activo = "ACT";
    public const string Inactivo = "INA";

    public static bool EsActivo(string? estado) =>
        string.Equals(estado, Activo, StringComparison.OrdinalIgnoreCase);
}
