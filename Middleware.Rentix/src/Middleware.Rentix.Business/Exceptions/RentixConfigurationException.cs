namespace Middleware.Rentix.Business.Exceptions;

/// <summary>
/// Configuración de RentixServices inválida o incompleta (p. ej. URL mal formada en Azure App Settings).
/// </summary>
public sealed class RentixConfigurationException : Exception
{
    public RentixConfigurationException(string message)
        : base(message)
    {
    }

    public int StatusCode => 503;
}
