namespace Rentix.Clientes.Business.Helpers;

public static class BookingNombreHelper
{
    public static (string Primero, string? Resto) Dividir(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return (string.Empty, null);

        var partes = texto.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length == 0)
            return (string.Empty, null);
        if (partes.Length == 1)
            return (partes[0], null);

        return (partes[0], string.Join(' ', partes.Skip(1)));
    }
}
