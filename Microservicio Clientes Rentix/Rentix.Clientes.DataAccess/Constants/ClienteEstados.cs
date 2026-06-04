namespace Rentix.Clientes.DataAccess.Constants;

public static class ClienteEstados
{
    public const string Activo = "ACT";
    public const string Inactivo = "INA";

    /// <summary>Solo para lógica en memoria. En IQueryable use comparación traducible (p. ej. <c>c.Estado.ToUpper() == Activo</c>).</summary>
    public static bool EsActivo(string? estado) =>
        string.Equals(estado, Activo, StringComparison.OrdinalIgnoreCase);
}
