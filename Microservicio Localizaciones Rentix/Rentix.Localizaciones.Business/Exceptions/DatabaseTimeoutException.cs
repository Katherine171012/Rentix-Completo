namespace Rentix.Localizaciones.Business.Exceptions;

public sealed class DatabaseTimeoutException : Exception
{
    public DatabaseTimeoutException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
