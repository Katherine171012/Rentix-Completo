namespace Middleware.Rentix.Business.Exceptions;

public sealed class BookingValidationException : Exception
{
    public BookingValidationException(string message, bool esFechasInvalidas = false)
        : base(message) =>
        EsFechasInvalidas = esFechasInvalidas;

    public bool EsFechasInvalidas { get; }

    public int StatusCode => EsFechasInvalidas ? 422 : 400;
}

public sealed class RentixIntegrationException : Exception
{
    public RentixIntegrationException(string message, int statusCode = 502)
        : base(message) =>
        StatusCode = statusCode;

    public int StatusCode { get; }
}
