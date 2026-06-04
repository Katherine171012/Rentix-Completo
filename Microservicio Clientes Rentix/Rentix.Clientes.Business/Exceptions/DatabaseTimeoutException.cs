namespace Rentix.Clientes.Business.Exceptions;

/// <summary>
/// Operación de base de datos que excedió el tiempo máximo permitido.
/// </summary>
public sealed class DatabaseTimeoutException : Exception
{
    public DatabaseTimeoutException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
